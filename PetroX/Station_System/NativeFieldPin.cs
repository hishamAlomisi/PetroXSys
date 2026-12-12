using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using dataAcess.Presentation;

namespace Station_System
{
    internal sealed class NativeFieldPin : CheckBox
    {
        private static readonly ConditionalWeakTable<Control, NativeFieldPin> buttons = new ConditionalWeakTable<Control, NativeFieldPin>();
        private static readonly ConditionalWeakTable<Control, object> watched = new ConditionalWeakTable<Control, object>();
        private static readonly object marker = new object();
        private readonly Control editor;
        private readonly Form owner;
        private readonly ToolTip tip = new ToolTip();

        internal static void Install(Form form)
        {
            Watch(form, form);
        }

        private static void Watch(Form form, Control control)
        {
            if (control == null || control.IsDisposed || (control is Form && control != form) ||
                control is DataGridView || control is System.Windows.Forms.Integration.ElementHost ||
                control is PetroXPeriodField || Equals(control.Tag, "PetroX.DisplayPreview") ||
                watched.TryGetValue(control, out _)) return;

            if (control is ComboBox combo)
            {
                watched.Add(control, marker);
                combo.DisplayMemberChanged += (s,e) => CheckEditor(form,combo);
                combo.DataSourceChanged += (s,e) => CheckEditor(form,combo);
                CheckEditor(form, combo);
                return;
            }
            if (control is DateTimePicker || control is TextBoxBase)
            {
                CheckEditor(form, control);
                return;
            }
            if (!(control is Panel || control is ContainerControl || control is GroupBox || control is TabControl || control.HasChildren)) return;
            watched.Add(control, marker);
            control.ControlAdded += (sender, args) => {
                var child = args.Control;
                if (form.IsDisposed || form.Disposing || child is NativeFieldPin) return;
                if (form.IsHandleCreated)
                    form.BeginInvoke(new Action(() => { if (!form.IsDisposed && form.Contains(child)) Watch(form, child); }));
                else
                {
                    EventHandler ready = null;
                    ready = (s,e) => { form.HandleCreated -= ready; if (form.Contains(child)) Watch(form, child); };
                    form.HandleCreated += ready;
                }
            };
            foreach (Control child in control.Controls.Cast<Control>().ToArray()) Watch(form, child);
        }

        private static void CheckEditor(Form form, Control editor)
        {
            if (editor.IsDisposed || editor.Parent == null || buttons.TryGetValue(editor,out _)) return;
            PetroXLabeledField field = null;
            for (Control p=editor.Parent;p!=null && p!=form;p=p.Parent)
            {
                if (p is PetroXPeriodField || p is DataGridView || p is Form || Equals(p.Tag,"PetroX.DisplayPreview")) return;
                if (p is PetroXLabeledField f) {field=f;break;}
            }
            string caption = field?.Caption ?? editor.AccessibleName ?? "";
            bool eligible = editor is ComboBox combo ? IsAccount(combo, caption)
                : editor is DateTimePicker ? IsEntryDate(form, editor, caption)
                : AccountSearchList(form, editor) != null;
            if (!eligible) return;
            var pin = new NativeFieldPin(form,editor,caption);
            buttons.Add(editor,pin);
            if (field != null)
            {
                field.Controls.Add(pin);
                field.LayoutField();
            }
            else if (RecordFieldBoard.IsSingleEditorHost(editor.Parent))
            {
                editor.Parent.Controls.Add(pin);
                editor.Parent.PerformLayout();
            }
            else WrapEditor(editor,pin);
            pin.Sync();
        }

        private static bool IsAccount(ComboBox combo, string caption)
        {
            string member=combo.DisplayMember.ToLowerInvariant();
            if (combo.Name.EndsWith("AccountNumber",StringComparison.OrdinalIgnoreCase) && combo.ValueMember == "Number") return true;
            if (member=="accountname" || member=="accountnumber") return true;
            if (member.Contains("currency") || member.Contains("group") || member.Contains("type") || member.Contains("customername")) return false;
            string key=(combo.Name+" "+caption).ToLowerInvariant();
            if (key.Contains("currency") || key.Contains("currenc") || key.Contains("عملة") || key.Contains("طريقة") || key.Contains("نوع") ||
                key.Contains("type") || key.Contains("group") || key.Contains("مجموعة") || key.Contains("مستوى") || key.Contains("level")) return false;
            if (combo.Name=="cmb_accounts" && combo.FindForm()?.GetType().Name.EndsWith("Cash",StringComparison.OrdinalIgnoreCase)==true) return false;
            return key.Contains("account") || key.Contains("حساب") || key.Contains("صندوق") || key.Contains("fund") ||
                key.Contains("found") || key.Contains("mored") || key.Contains("المورد") || key.Contains("الموردة");
        }

        private static bool IsEntryDate(Form form, Control editor,string caption)
        {
            string name=editor.Name.Replace("_","").ToLowerInvariant();
            if (caption.Contains("عرض") || form is PL.frm_Searsh || form is PL.frm_DisplaySettings) return false;
            return name=="dtp" || name=="dtpdate" || name=="dtpmatching" || name=="dtpproduct" || name=="senddtp" ||
                name=="dtpeffectiveat" || name=="dtphistoryeffectiveat";
        }

        // These account searches use a text editor and a separate list of matching accounts.
        private static ListBox AccountSearchList(Form form, Control editor)
        {
            string listName;
            if (editor.Name == "cmb_accounts" && form is PL.frm_ProfessorNoteBook)
                listName = "lb_accounts";
            else if (editor.Name == "txtAccountName" && form is dataAcess.forms.frmAccountsReports)
                listName = "lbxAccounts";
            else return null;
            return form.Controls.Find(listName, true).OfType<ListBox>().FirstOrDefault();
        }

        // A few setup pages retain a table/flow panel instead of using a record field or slot.
        private static void WrapEditor(Control input, NativeFieldPin pin)
        {
            var parent=input.Parent;
            var table=parent as TableLayoutPanel;
            int index=parent.Controls.GetChildIndex(input);
            var cell=table?.GetPositionFromControl(input) ?? new TableLayoutPanelCellPosition();
            int columns=table?.GetColumnSpan(input) ?? 1, rows=table?.GetRowSpan(input) ?? 1;
            var host=new Panel {Name="pinHost_"+input.Name,Bounds=input.Bounds,Anchor=input.Anchor,Dock=input.Dock,Margin=input.Margin,
                TabIndex=input.TabIndex,TabStop=false,BindingContext=input.BindingContext};
            parent.SuspendLayout();
            try
            {
                input.Dock=DockStyle.None;input.Anchor=AnchorStyles.Top|AnchorStyles.Left;
                PetroXCompactFields.AddToFieldHost(host, input);
                host.Controls.Add(pin);
                if(table!=null){table.Controls.Add(host,cell.Column,cell.Row);table.SetColumnSpan(host,columns);table.SetRowSpan(host,rows);}
                else parent.Controls.Add(host);
                parent.Controls.SetChildIndex(host,index);
                host.Layout+=(s,e)=>{var b=Reserve(input,host.ClientRectangle);int h=Math.Min(input.PreferredSize.Height,b.Height);input.SetBounds(b.X,b.Y+(b.Height-h)/2,b.Width,h);};
                host.PerformLayout();
            }
            finally {parent.ResumeLayout(true);}
        }

        private NativeFieldPin(Form owner,Control editor,string caption)
        {
            this.owner=owner;this.editor=editor;
            Name="pin_"+editor.Name;AccessibleName="تثبيت "+(caption.Length==0?"قيمة الحقل":caption);
            Appearance=Appearance.Button;FlatStyle=FlatStyle.Flat;TabStop=true;CausesValidation=false;TabIndex=editor.TabIndex+1;
            Cursor=Cursors.Hand;Margin=Padding.Empty;FlatAppearance.BorderSize=0;
            SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);
            CheckedChanged+=(s,e)=>{EntryFieldPins.SetPinned(owner,editor,Checked,Capture);Sync();};
            editor.EnabledChanged+=(s,e)=>Sync();editor.VisibleChanged+=(s,e)=>Sync();
            editor.Disposed+=(s,e)=>Dispose();
        }

        private void Sync()
        {
            if (IsDisposed || editor.IsDisposed) return;
            Visible=RecordFormLayout.LocalVisible(editor);Enabled=editor.Enabled;
            tip.SetToolTip(this,Checked?"إلغاء تثبيت قيمة الحقل":"تثبيت قيمة الحقل");
            Invalidate();
        }

        internal static int ExtraWidth(Control editor) => buttons.TryGetValue(editor,out _) ? Math.Max(14,(int)Math.Round(22*PetroXDisplay.DesignScaleFactor(editor))) : 0;
        internal static bool IsPinned(Control editor) => buttons.TryGetValue(editor,out var pin) && pin.Checked;

        internal static Rectangle Reserve(Control editor,Rectangle bounds)
        {
            if(!buttons.TryGetValue(editor,out var pin) || pin.IsDisposed) return bounds;
            int width=Math.Min(ExtraWidth(editor),Math.Max(0,bounds.Width-1));
            var rect=new Rectangle(bounds.Left,bounds.Top,width,bounds.Height);
            if(pin.Bounds!=rect)pin.Bounds=rect;
            return Rectangle.FromLTRB(rect.Right,bounds.Top,bounds.Right,bounds.Bottom);
        }

        private Action Capture()
        {
            if (editor is DateTimePicker date)
            {
                DateTime value=date.Value;bool check=date.Checked;
                return ()=>{if(date.IsDisposed)return;if(date.Value!=value && value>=date.MinDate && value<=date.MaxDate)date.Value=value;
                    if(date.ShowCheckBox && date.Checked!=check)date.Checked=check;};
            }
            if (editor is TextBoxBase search)
            {
                var results = AccountSearchList(owner, search);
                object selected = results?.SelectedValue;
                string query = search.Text;
                var number = owner.Controls.Find("txt_from_acco_number", true).FirstOrDefault();
                string previousNumber = number?.Text;
                return () => {
                    if (search.IsDisposed || results == null || results.IsDisposed) return;
                    if (search.Text != query) search.Text = query;
                    if (selected == null) results.ClearSelected();
                    else SelectKey(results, results.Items, selected);
                    if (number != null && !number.IsDisposed)
                        number.Text = selected == null || SameKey(results.SelectedValue, selected) ? previousNumber : "";
                };
            }
            var combo=(ComboBox)editor;
            object id=combo.SelectedValue,item=combo.SelectedItem;
            string text=combo.Text;
            bool bound=id!=null && combo.ValueMember.Length>0;
            return ()=>{
                if(combo.IsDisposed)return;
                if(bound)
                {
                    SelectKey(combo, combo.Items, id);
                }
                else if(item!=null)
                {
                    int index=combo.Items.IndexOf(item);
                    if(index<0) index=combo.FindStringExact(text);
                    if(combo.SelectedIndex!=index)combo.SelectedIndex=index;
                }
                else
                {
                    if(combo.SelectedIndex!=-1)combo.SelectedIndex=-1;
                    if(combo.DropDownStyle!=ComboBoxStyle.DropDownList && combo.Text!=text)combo.Text=text;
                }
                // Older voucher forms post the ID from a hidden textbox which their clear routine also resets.
                string companion=null;
                switch(combo.Name.ToLowerInvariant()){
                    case "cmb_accounts":case "cmb_g_accounts":companion="txt_acco_id";break;
                    case "cmb_from_account":companion="txt_from_acco_id";break;
                    case "cmb_to_account":companion="txt_to_acco_id";break;
                }
                if(companion!=null && bound && owner.Controls.Find(companion,true).FirstOrDefault() is TextBoxBase key)
                {
                    string restored=Convert.ToString(combo.SelectedValue,CultureInfo.InvariantCulture);
                    if(key.Text!=restored)key.Text=restored;
                }
            };
        }

        private static void SelectKey(ListControl list, IList items, object id)
        {
            if (SameKey(list.SelectedValue, id)) return;
            if (list.DataSource != null && list.ValueMember.Length > 0)
            {
                var property = list.BindingContext[list.DataSource].GetItemProperties().Find(list.ValueMember, true);
                for (int index = 0; property != null && index < items.Count; index++)
                    if (SameKey(property.GetValue(items[index]), id))
                    {
                        list.SelectedIndex = index;
                        return;
                    }
            }
            list.SelectedIndex = -1;
        }

        private static bool SameKey(object a,object b) => a!=null && b!=null &&
            string.Equals(Convert.ToString(a,CultureInfo.InvariantCulture),Convert.ToString(b,CultureInfo.InvariantCulture),StringComparison.Ordinal);

        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;g.Clear(Checked?Color.FromArgb(208,227,250):ClientRectangle.Contains(PointToClient(MousePosition))?Color.FromArgb(229,239,251):Color.FromArgb(246,249,254));
            float size=Math.Max(1,Math.Min(Math.Min(Width-5,Height-4),16*PetroXDisplay.DesignScaleFactor(editor)));
            g.SmoothingMode=SmoothingMode.AntiAlias;g.TranslateTransform((Width-size)/2,(Height-size)/2);g.ScaleTransform(size/16,size/16);
            var ink=!Enabled?Color.FromArgb(155,169,185):Checked?Color.FromArgb(24,89,148):Color.FromArgb(85,112,141);
            using(var pen=new Pen(ink,1.45f){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round})
            using(var path=new GraphicsPath())
            {
                path.AddPolygon(new[]{new Point(9,1),new Point(15,7),new Point(13,8),new Point(11,7),new Point(8,10),new Point(7,13),new Point(2,8),new Point(5,7),new Point(8,4),new Point(7,3)});
                if(Checked)using(var fill=new SolidBrush(Color.FromArgb(163,198,234)))g.FillPath(fill,path);
                g.DrawPath(pen,path);g.DrawLine(pen,5,11,1,15);
            }
            g.ResetTransform();
            if(Focused && ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-1,-1));
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing){EntryFieldPins.SetPinned(owner,editor,false,null);tip.Dispose();}
            base.Dispose(disposing);
        }
    }
}
