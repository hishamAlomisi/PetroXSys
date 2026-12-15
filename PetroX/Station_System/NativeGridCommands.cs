using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using dataAcess.Presentation;

namespace Station_System
{
    internal static class GridCommandNames
    {
        internal static readonly string[] Labels = { "إخفاء العمود المحدد", "حفظ عرض الأعمدة", "استعادة عرض الأعمدة الافتراضي", "عدد الصفوف", "إجمالي العمود" };
        internal static readonly string[] Gestures = { "Ctrl+H", "Ctrl+Shift+S", "Ctrl+Shift+D", "Ctrl+Y", "Ctrl+T" };
        internal static readonly Keys[] KeysForCommand = { Keys.Control|Keys.H, Keys.Control|Keys.Shift|Keys.S, Keys.Control|Keys.Shift|Keys.D, Keys.Control|Keys.Y, Keys.Control|Keys.T };
    }

    internal sealed class NativeGridCommands : GridColumnLayout<DataGridViewColumn>
    {
        private static readonly ConditionalWeakTable<DataGridView,NativeGridCommands> tables = new ConditionalWeakTable<DataGridView,NativeGridCommands>();
        private static ShortcutFilter shortcuts;
        private readonly DataGridView grid;
        private readonly ContextMenuStrip menu = new ContextMenuStrip { RightToLeft = RightToLeft.Yes };
        private readonly ToolStripMenuItem[] items = new ToolStripMenuItem[5];
        private ToolStripMenuItem more;
        private ContextMenuStrip legacy;
        private DataGridViewColumn target;
        private bool mouseMenu, queued;
        private Action resetStyle;
        private readonly ToolStripMenuItem[] alignments = new ToolStripMenuItem[3];
        private readonly ToolStripMenuItem wrapText = new ToolStripMenuItem("التفاف النص") { CheckOnClick = false };
        private readonly ToolStripMenuItem autoSize = new ToolStripMenuItem("العرض التلقائي للعمود");
        private readonly Dictionary<DataGridViewColumn,bool> automatic = new Dictionary<DataGridViewColumn,bool>();
        private DataGridViewAutoSizeRowsMode originalRowSizing;
        internal Func<bool> Ready { get; set; }

        internal static NativeGridCommands Attach(DataGridView grid, Form form)
        {
            if (shortcuts == null) Application.AddMessageFilter(shortcuts = new ShortcutFilter());
            return tables.GetValue(grid, g => new NativeGridCommands(g, form));
        }
        internal static bool AttachLegacy(DataGridView grid, ContextMenuStrip actions)
        {
            if (!tables.TryGetValue(grid,out var controller)) return false;
            controller.UseLegacy(actions);
            return true;
        }
        internal void SetResetStyle(Action reset) => resetStyle = reset;
        protected override void AfterRestore() => resetStyle?.Invoke();
        private NativeGridCommands(DataGridView grid, Form owner) : base(owner.GetType().FullName + "/" + grid.Name)
        {
            this.grid = grid;
            originalRowSizing = grid.AutoSizeRowsMode;
            menu.Name = "recordColumnMenu";
            for (int i=0;i<items.Length;i++)
            {
                int command = i;
                var item = new ToolStripMenuItem(GridCommandNames.Labels[i]) { ShortcutKeyDisplayString = GridCommandNames.Gestures[i] };
                item.Click += (s,e) => Execute(command,target);
                menu.Items.Add(items[i] = item);
            }
            var alignmentMenu = new ToolStripMenuItem("محاذاة النص");
            for (int i=0;i<alignments.Length;i++)
            {
                string alignment = GridTextPresentation.Alignments[i];
                var item = alignments[i] = new ToolStripMenuItem(GridTextPresentation.Labels[i]);
                item.Click += (s,e) => SetPresentation(target,alignment,null);
                alignmentMenu.DropDownItems.Add(item);
            }
            wrapText.Click += (s,e) => { if (CanWrap(target)) SetPresentation(target,null,!IsWrapped(target)); };
            menu.Items.Add(alignmentMenu);
            menu.Items.Add(wrapText);
            autoSize.Click += (s,e) => { if(target!=null)SetPresentation(target,null,null,!Automatic(target)); };
            menu.Items.Add(autoSize);
            if (grid.ContextMenuStrip != null) UseLegacy(grid.ContextMenuStrip);
            grid.ContextMenuStrip = menu;
            menu.KeyDown += (s,e) => {
                int command = Array.IndexOf(GridCommandNames.KeysForCommand,e.KeyData);
                if (command < 0) return;
                e.SuppressKeyPress = true; menu.Close(); Execute(command,target);
            };
            menu.Opening += (s,e) => {
                if (!mouseMenu) target = grid.CurrentCell?.OwningColumn;
                mouseMenu = false;
                autoSize.Enabled=target?.Visible==true && target.CellTemplate is DataGridViewTextBoxCell;
                autoSize.Checked=target!=null && Automatic(target);
                items[0].Enabled = target?.Visible == true;
                items[4].Enabled = CanTotal(target);
                alignmentMenu.Enabled = target?.Visible == true;
                for (int i=0;i<alignments.Length;i++) alignments[i].Checked = target != null && Alignment(target) == GridTextPresentation.Alignments[i];
                wrapText.Enabled = CanWrap(target);
                wrapText.Checked = target != null && IsWrapped(target);
            };
            grid.MouseDown += MouseDown;
            grid.MouseUp += (s,e) => { EndResize(); };
            grid.MouseCaptureChanged += (s,e) => { if (Dragging && !grid.Capture && Control.MouseButtons==MouseButtons.None) EndResize(); };
            grid.ColumnAdded += (s,e) => Queue();
            grid.ColumnStateChanged += (s,e) => {
                if (!Changing && (e.StateChanged & DataGridViewElementStates.Visible) != 0) Queue();
            };
            grid.ColumnRemoved += (s,e) => { automatic.Remove(e.Column); Forget(e.Column); };
            grid.DataBindingComplete += (s,e) => Queue();
            grid.CellValueChanged += (s,e) => Queue();
            grid.FontChanged += (s,e) => Queue();
            grid.DefaultCellStyleChanged += (s,e) => Queue();
            grid.ColumnDefaultCellStyleChanged += (s,e) => Queue();
            grid.CellToolTipTextNeeded += (s,e) => {
                if(e.RowIndex < 0 || e.ColumnIndex < 0 || !(grid.Columns[e.ColumnIndex].CellTemplate is DataGridViewTextBoxCell))return;
                var column = grid.Columns[e.ColumnIndex];
                string display = dataAcess.DisplayNumbers.CellText(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value,
                    column.HeaderText + " " + column.DataPropertyName);
                if(display != null)e.ToolTipText = display;
            };
            grid.CellFormatting += (s,e) => {
                if (e.ColumnIndex >= 0 && automatic.TryGetValue(grid.Columns[e.ColumnIndex], out bool fit) && fit)
                    e.CellStyle.WrapMode = DataGridViewTriState.False;
            };
            grid.RowsAdded += (s,e) => Queue();
            grid.RowsRemoved += (s,e) => Queue();
            grid.ReadOnlyChanged += (s,e) => Queue();
            grid.ColumnHeaderCellChanged += (s,e) => Queue();
            grid.ColumnHeadersDefaultCellStyleChanged += (s,e) => Queue();
            grid.HandleCreated += (s,e) => Queue();
            grid.VisibleChanged += (s,e) => Queue();
            grid.Disposed += (s,e) => { if (more != null && legacy?.OwnerItem == more) more.DropDown = null; menu.Dispose(); };
            Queue();
        }

        private void UseLegacy(ContextMenuStrip actions)
        {
            legacy = actions;
            if (more != null) return;
            menu.Items.Add(new ToolStripSeparator());
            more = new ToolStripMenuItem("خيارات السجل");
            more.DropDownItems.Add(new ToolStripMenuItem());
            more.DropDownOpening += (s,e) => more.DropDown = legacy;
            menu.Items.Add(more);
            menu.Opening += (s,e) => { if (legacy != null) more.DropDown = legacy; };
        }
        internal void Queue()
        {
            if (queued || grid.IsDisposed || grid.Disposing || !grid.IsHandleCreated) return;
            queued = true;
            grid.BeginInvoke(new Action(() => {
                queued = false;
                if (grid.IsDisposed || !grid.Visible || Dragging || Ready?.Invoke()==false) return;
                grid.AllowUserToResizeColumns = true;
                foreach (var col in Columns.Where(Visible))
                    if (!Automatic(col)) col.Resizable = DataGridViewTriState.True;
                Synchronize();
            }));
        }
        protected override IEnumerable<DataGridViewColumn> Columns => grid.Columns.Cast<DataGridViewColumn>();
        protected override string Key(DataGridViewColumn col) => !string.IsNullOrEmpty(col.Name) ? col.Name :
            !string.IsNullOrEmpty(col.DataPropertyName) ? col.DataPropertyName : col.HeaderText;
        protected override bool Visible(DataGridViewColumn col) => col.Visible;
        protected override bool MayShow(DataGridViewColumn col) => GridNavigation.CanShow(col);
        protected override void Show(DataGridViewColumn col,bool visible) => col.Visible = visible;
        protected override double Width(DataGridViewColumn col) => col.Width*96d/grid.DeviceDpi;
        protected override void SetWidth(DataGridViewColumn col,double dips)
        {
            if (col.AutoSizeMode != DataGridViewAutoSizeColumnMode.None) col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            int px=Math.Max(2,Math.Min(65536,(int)Math.Round(dips*grid.DeviceDpi/96d)));
            if (col.MinimumWidth>px) col.MinimumWidth=px;
            if (col.Width!=px) col.Width=px;
        }
        private string Alignment(DataGridViewColumn column)
        {
            var alignment = column.InheritedStyle.Alignment;
            if (alignment == DataGridViewContentAlignment.TopCenter || alignment == DataGridViewContentAlignment.MiddleCenter || alignment == DataGridViewContentAlignment.BottomCenter) return "Center";
            if (alignment == DataGridViewContentAlignment.TopLeft || alignment == DataGridViewContentAlignment.MiddleLeft || alignment == DataGridViewContentAlignment.BottomLeft) return "Left";
            return "Right";
        }
        private bool IsWrapped(DataGridViewColumn column) => column.InheritedStyle.WrapMode == DataGridViewTriState.True;
        private bool DefaultAutomatic(DataGridViewColumn column) => column.CellTemplate is DataGridViewTextBoxCell && GridTextPresentation.Automatic(column.ValueType,column.DataPropertyName+" "+column.Name,column.HeaderText,grid.ReadOnly || column.ReadOnly);
        private bool Automatic(DataGridViewColumn column) => automatic.TryGetValue(column,out bool value) ? value : DefaultAutomatic(column);
        private bool CanWrap(DataGridViewColumn column) => column?.Visible == true && column.CellTemplate is DataGridViewTextBoxCell &&
            GridTextPresentation.TextColumn(column.ValueType,Records().Select(row => row.Cells[column.Index].Value));
        protected override void ReadPresentation(DataGridViewColumn column, GridColumnChoice choice)
        { choice.Alignment = Alignment(column); choice.Wrap = IsWrapped(column); choice.AutoSize=Automatic(column); }
        protected override void ApplyPresentation(DataGridViewColumn column, GridColumnChoice choice)
        {
            bool fit=column.CellTemplate is DataGridViewTextBoxCell && (choice.AutoSize ?? (choice.Wrap==true ? false : DefaultAutomatic(column)));
            automatic[column]=fit;
            if (choice.Alignment == "Right") column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            else if (choice.Alignment == "Left") column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            else if (choice.Alignment == "Center") column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            if (choice.Wrap.HasValue) column.DefaultCellStyle.WrapMode = choice.Wrap.Value && CanWrap(column) ? DataGridViewTriState.True : DataGridViewTriState.False;
            if(fit)
            {
                column.DefaultCellStyle.WrapMode=DataGridViewTriState.False;
                var header = column.HeaderCell.InheritedStyle;
                int title = TextRenderer.MeasureText(column.HeaderText, header.Font ?? grid.Font,
                    Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width + header.Padding.Horizontal + 2;
                int preferred = grid.ColumnHeadersVisible ? column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.ColumnHeader, true) : 0;
                column.MinimumWidth = Math.Min(65536, Math.Max(title, preferred));
                column.AutoSizeMode = grid.ColumnHeadersVisible ? DataGridViewAutoSizeColumnMode.AllCells : DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
                if (grid is RecordLedger ledger) ledger.ResizeToRenderedText(column);
                column.Resizable=DataGridViewTriState.False;
            }
            else
            {
                if(column.AutoSizeMode==DataGridViewAutoSizeColumnMode.AllCells ||
                    column.AutoSizeMode==DataGridViewAutoSizeColumnMode.AllCellsExceptHeader)column.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;
                column.Resizable=DataGridViewTriState.True;
            }
            grid.AutoSizeRowsMode = Columns.Any(IsWrapped) ? DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders : originalRowSizing;
            grid.InvalidateColumn(column.Index);
        }
        protected override Action CapturePresentationDefault(DataGridViewColumn column)
        {
            var alignment = column.DefaultCellStyle.Alignment;
            var wrap = column.DefaultCellStyle.WrapMode;
            return () => { column.DefaultCellStyle.Alignment = alignment; column.DefaultCellStyle.WrapMode = wrap;
                automatic.Remove(column);ApplyPresentation(column,new GridColumnChoice {Alignment=Alignment(column),Wrap=wrap==DataGridViewTriState.True,AutoSize=DefaultAutomatic(column)});
                grid.AutoSizeRowsMode = Columns.Any(IsWrapped) ? DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders : originalRowSizing; };
        }
        protected override Action CaptureDefault(DataGridViewColumn col)
        {
            var mode=col.AutoSizeMode;
            float weight=col.FillWeight;
            int minimum=col.MinimumWidth;
            double width=Width(col);
            return () => { SetWidth(col,width); col.MinimumWidth=minimum; col.FillWeight=weight; col.AutoSizeMode=mode; };
        }
        private void MouseDown(object sender, MouseEventArgs e)
        {
            var hit=grid.HitTest(e.X,e.Y);
            if (e.Button==MouseButtons.Right)
            {
                target=hit.ColumnIndex>=0 ? grid.Columns[hit.ColumnIndex] : null;
                mouseMenu=true;
            }
            if (e.Button!=MouseButtons.Left || hit.Type!=DataGridViewHitTestType.ColumnHeader) return;
            var rect=grid.GetCellDisplayRectangle(hit.ColumnIndex,-1,false);
            int tolerance=Math.Max(4,4*grid.DeviceDpi/96);
            int left = Math.Abs(rect.Left - e.X), right = Math.Abs(rect.Right - e.X);
            if (Math.Min(left, right) > tolerance) return;
            var resized = grid.Columns[hit.ColumnIndex];
            bool leading = grid.RightToLeft == RightToLeft.Yes ? right < left : left < right;
            if (leading) resized = Columns.Where(c => Visible(c) && c.DisplayIndex < resized.DisplayIndex).OrderBy(c => c.DisplayIndex).LastOrDefault();
            if (resized == null || Automatic(resized)) return;
            BeginResize();
            // Snapshot before changing Fill mode so resizing one column cannot resize its neighbours.
            var widths=Columns.Where(c=>Visible(c) && !Automatic(c)).Select(c=>new { Column=c, Value=Width(c) }).ToArray();
            foreach (var item in widths) SetWidth(item.Column,item.Value);
            resized.MinimumWidth=Math.Min(resized.MinimumWidth,tolerance*3);
        }
        private IEnumerable<DataGridViewRow> Records()
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow || !row.Visible || row.DataBoundItem is DataRowView view && GridSummaryRows.Contains(view.Row)) continue;
                if (row.Cells.Cast<DataGridViewCell>().Any(c=>!GridNumbers.Empty(c.Value))) yield return row;
            }
        }
        internal int RecordCount() => Records().Count();
        internal bool Total(DataGridViewColumn column, out decimal sum)
        {
            sum=0;
            if (column == null || !column.Visible || !(column.CellTemplate is DataGridViewTextBoxCell)) return false;
            return GridNumbers.TryTotal(Records().Select(row=>row.Cells[column.Index].Value),column.ValueType,out sum);
        }
        private bool CanTotal(DataGridViewColumn column) => column?.Visible==true && column.CellTemplate is DataGridViewTextBoxCell &&
            (GridNumbers.NumericType(column.ValueType) || Total(column,out _));
        private void Execute(int command, DataGridViewColumn col)
        {
            try
            {
                switch (command)
                {
                    case 0: Hide(col); break;
                    case 1: Save(); break;
                    case 2: Restore(); break;
                    case 3: Result(3,RecordCount().ToString()); break;
                    case 4: if (Total(col,out var sum)) Result(4,col.HeaderText + Environment.NewLine + dataAcess.DisplayNumbers.Format(sum)); break;
                }
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
            { MessageBox.Show(grid,ex.Message,GridCommandNames.Labels[command],MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }
        private void Result(int command,string value) => MessageBox.Show(grid,value,GridCommandNames.Labels[command],MessageBoxButtons.OK,
            MessageBoxIcon.Information,MessageBoxDefaultButton.Button1,MessageBoxOptions.RightAlign|MessageBoxOptions.RtlReading);

        private sealed class ShortcutFilter : IMessageFilter
        {
            public bool PreFilterMessage(ref Message message)
            {
                if (message.Msg!=0x100 || (Control.ModifierKeys & Keys.Control)==0) return false;
                int cmd=Array.IndexOf(GridCommandNames.KeysForCommand,Control.ModifierKeys | (Keys)message.WParam.ToInt32());
                if (cmd<0) return false;
                for (Control c=Control.FromChildHandle(message.HWnd);c!=null;c=c.Parent)
                    if (c is DataGridView g && tables.TryGetValue(g,out var controller))
                    {
                        var column=controller.menu.Visible ? controller.target : g.CurrentCell?.OwningColumn;
                        if (controller.menu.Visible) controller.menu.Close();
                        controller.Execute(cmd,column);
                        return true;
                    }
                return false;
            }
        }
    }
}
