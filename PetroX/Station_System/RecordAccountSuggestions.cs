using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;
using dataAcess.Presentation;
using Station_System.PL;

namespace Station_System
{
    internal sealed class RecordAccountSuggestions : IMessageFilter
    {
        private static readonly ConditionalWeakTable<ComboBox,RecordAccountSuggestions> attached=new ConditionalWeakTable<ComboBox,RecordAccountSuggestions>();
        private static readonly PropertyInfo componentEvents=typeof(Component).GetProperty("Events",BindingFlags.Instance|BindingFlags.NonPublic);
        private static readonly FieldInfo textChangedKey=typeof(Control).GetField("EventText",BindingFlags.Static|BindingFlags.NonPublic);
        private readonly ComboBox editor;
        private readonly ListBox options;
        private readonly ToolStripDropDown popup;
        private readonly ToolStripControlHost listHost;
        private string query="";
        private bool choosing,filtering,refreshQueued;
        private string pendingQuery;
        internal static bool IsAccount(ComboBox editor,string caption)
        {
            string displayMember = new BindingMemberInfo(editor.DisplayMember).BindingField;
            if (IsAccountName(displayMember)) return true;
            if (editor.Items.Count > 0)
            {
                if (editor.Items[0] is DailySalesPaymentAccount || editor.Items[0] is BasicSystemAccount) return true;
                if (editor.Items[0] is DataRowView row &&
                    (row.DataView.Table.Columns.Contains("AccountNumber") || row.DataView.Table.Columns.Contains("رقم الحساب")) &&
                    (string.IsNullOrEmpty(displayMember) || string.Equals(displayMember,"Name",StringComparison.OrdinalIgnoreCase))) return true;
            }
            string key=(editor.Name+" "+caption).ToLowerInvariant();
            return (key.Contains("account") || key.Contains("حساب") || key.Contains("صندوق") || key.Contains("fund")) &&
                !(key.Contains("type") || key.Contains("group") || key.Contains("نوع") || key.Contains("مجموعة"));
        }
        private static bool IsAccountName(string column) => string.Equals(column,"accountName",StringComparison.OrdinalIgnoreCase) ||
            string.Equals(column,"fundName",StringComparison.OrdinalIgnoreCase) || column=="اسم الحساب" || column=="اسم الصندوق" ||
            column=="الحساب" || column=="الصندوق";

        internal static bool HasPopup(ComboBox editor) => attached.TryGetValue(editor, out _);
        internal static void Attach(ComboBox editor,string caption)
        {
            if (!IsAccount(editor,caption)) return;
            attached.GetValue(editor,c=>new RecordAccountSuggestions(c));
        }

        internal static void CloseFor(ComboBox editor)
        {
            if (attached.TryGetValue(editor, out var suggestions)) suggestions.Close();
        }

        private RecordAccountSuggestions(ComboBox combo)
        {
            editor=combo;
            if(editor.AutoCompleteSource==AutoCompleteSource.ListItems)editor.AutoCompleteMode=AutoCompleteMode.None;
            options=new ListBox{BorderStyle=BorderStyle.None,IntegralHeight=false,TabStop=false,RightToLeft=RightToLeft.Yes};
            listHost=new ToolStripControlHost(options){AutoSize=false,Padding=Padding.Empty,Margin=Padding.Empty};
            popup=new ToolStripDropDown{AutoSize=false,Padding=Padding.Empty,Margin=Padding.Empty,AutoClose=false};
            popup.Items.Add(listHost);
            options.MouseUp+=(s,e)=>{if(e.Button==MouseButtons.Left && options.IndexFromPoint(e.Location)>=0)Choose();};
            editor.KeyPress+=(s,e)=>{
                if(NativeInputState.HasEditor(editor) || editor.DropDownStyle!=ComboBoxStyle.DropDownList || char.IsControl(e.KeyChar))return;
                e.Handled=true;query+=e.KeyChar;Show(query);
            };
            editor.TextUpdate += (s,e) => QueueMatches();
            editor.DropDown+=(s,e)=>Close();
            editor.VisibleChanged+=(s,e)=>{if(!editor.Visible)Close();};
            editor.Leave+=(s,e)=>{if(editor.IsHandleCreated)editor.BeginInvoke(new Action(()=>{if(!editor.ContainsFocus && !popup.ContainsFocus)Close();}));};
            popup.Closed+=(s,e)=>{query="";if(filtering){Application.RemoveMessageFilter(this);filtering=false;}};
            editor.Disposed+=(s,e)=>{Close();popup.Dispose();};
        }
        private void QueueMatches()
        {
            if (choosing || !editor.ContainsFocus) return;
            pendingQuery = editor.Text;
            if (pendingQuery.Length == 0) { Close(); return; }
            if (refreshQueued) return;
            refreshQueued = true;
            // TextUpdate can run before the Win32 edit has moved the caret after the inserted
            // character. Open the popup once that edit, including an IME composition, is done.
            editor.BeginInvoke(new Action(() =>
            {
                refreshQueued = false;
                var text = pendingQuery;
                pendingQuery = null;
                if (text != null && !editor.IsDisposed && editor.ContainsFocus && !editor.DroppedDown && text == editor.Text)
                    Show(text);
            }));
        }

        private void Close(){pendingQuery=null;query="";if(popup.Visible)popup.Close();}
        private void Show(string text)
        {
            text=text.Trim();
            if(choosing || text.Length==0){Close();return;}
            options.Font=editor.Font;
            options.BeginUpdate();
            try
            {
                options.Items.Clear();
                foreach(var item in editor.Items)
                {
                    string label=editor.GetItemText(item);
                    string name=label, number=null;
                    if (item is DailySalesPaymentAccount account) { name=account.Name; number=account.Number; }
                    else if (item is BasicSystemAccount basicAccount) { name=basicAccount.Name; number=basicAccount.Number; }
                    else if (item is DataRowView row)
                    {
                        var columns=row.DataView.Table.Columns;
                        if (columns.Contains("AccountName")) name=Convert.ToString(row["AccountName"]);
                        if (columns.Contains("AccountNumber")) number=Convert.ToString(row["AccountNumber"]);
                        else if (columns.Contains("رقم الحساب")) number=Convert.ToString(row["رقم الحساب"]);
                    }
                    if(AccountTypingSearch.Matches(name,number,text))
                        options.Items.Add(new Match(item,label));
                }
            }finally{options.EndUpdate();}
            if(options.Items.Count==0){if(popup.Visible)popup.Close();return;}
            options.SelectedIndex=0;
            var size=new Size(editor.Width,Math.Min(6,options.Items.Count)*options.ItemHeight+4);
            options.Size=listHost.Size=popup.Size=size;
            if(!popup.Visible)
            {
                var point=editor.PointToScreen(new Point(0,editor.Height));
                if(point.Y+size.Height>Screen.FromControl(editor).WorkingArea.Bottom)point.Y-=editor.Height+size.Height;
                int start = editor.SelectionStart, length = editor.SelectionLength;
                popup.Show(point);
                if (!editor.ContainsFocus) editor.Focus();
                if (editor.DropDownStyle != ComboBoxStyle.DropDownList)
                    editor.Select(start, length);
                if(!filtering){Application.AddMessageFilter(this);filtering=true;}
            }
        }
        private void Choose()
        {
            var match=options.SelectedItem as Match;
            if(match==null)return;
            choosing=true;
            try{editor.SelectedItem=match.Item;Close();editor.Focus();}
            finally{choosing=false;}
        }
        private void SelectHighlightedItem()
        {
            var match=options.SelectedItem as Match;
            if(match==null)return;
            choosing=true;
            try
            {
                var events=componentEvents?.GetValue(editor,null) as EventHandlerList;
                var key=textChangedKey?.GetValue(null);
                var handlers=events!=null && key!=null?events[key]:null;
                if(handlers!=null)events.RemoveHandler(key,handlers);
                try{editor.SelectedItem=match.Item;}
                finally{if(handlers!=null)events.AddHandler(key,handlers);}
                if(editor is IDataGridViewEditingControl gridEditor && gridEditor.EditingControlDataGridView is DataGridView grid)
                {
                    gridEditor.EditingControlValueChanged=true;
                    grid.NotifyCurrentCellDirty(true);
                }
            }
            finally{choosing=false;}
        }
        public bool PreFilterMessage(ref Message m)
        {
            if(!popup.Visible)return false;
            if(m.Msg==0x201 || m.Msg==0x204 || m.Msg==0x207 || m.Msg==0xA1)
            {
                var pt=Control.MousePosition;
                if(!popup.Bounds.Contains(pt) && !editor.RectangleToScreen(editor.ClientRectangle).Contains(pt))Close();
                return false;
            }
            if(m.Msg!=0x100 || !(editor.ContainsFocus || popup.ContainsFocus))return false;
            switch((Keys)m.WParam.ToInt32())
            {
                case Keys.Up:options.SelectedIndex=Math.Max(0,options.SelectedIndex-1);SelectHighlightedItem();return true;
                case Keys.Down:options.SelectedIndex=Math.Min(options.Items.Count-1,options.SelectedIndex+1);SelectHighlightedItem();return true;
                case Keys.Enter:Choose();return true;
                case Keys.Escape:Close();return true;
                case Keys.Tab:Close();return false;
                case Keys.Back:
                    if(editor.DropDownStyle==ComboBoxStyle.DropDownList && query.Length>0){query=query.Substring(0,query.Length-1);Show(query);return true;}
                    break;
            }
            return false;
        }
        private sealed class Match
        {
            internal readonly object Item;
            private readonly string label;
            internal Match(object item,string text){Item=item;label=text;}
            public override string ToString()=>label;
        }
    }
}
