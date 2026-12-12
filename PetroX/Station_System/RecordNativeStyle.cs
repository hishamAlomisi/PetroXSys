using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Presentation;
using DevComponents.DotNetBar;
using PL=Station_System.PL;
using Padding=System.Windows.Forms.Padding;

namespace Station_System
{
    internal static class RecordNativeStyle
    {
        private static readonly Color ink=Color.FromArgb(17,40,79), labelInk=Color.FromArgb(19,61,112), edit=Color.FromArgb(248,250,254),caption=Color.FromArgb(205,225,250);
        private static readonly ConditionalWeakTable<DisplayPreferences,DisplayPreferences> palettes=new ConditionalWeakTable<DisplayPreferences,DisplayPreferences>();
        private static readonly ConditionalWeakTable<DataGridView,GridPresentation> grids=new ConditionalWeakTable<DataGridView,GridPresentation>();
        private static readonly ConditionalWeakTable<Control,object> focusColors=new ConditionalWeakTable<Control,object>();
        private static readonly ConditionalWeakTable<TextBoxBase,object> numbers=new ConditionalWeakTable<TextBoxBase,object>();
        internal static DisplayPreferences Palette(DisplayPreferences p) => palettes.GetValue(p,source=>{
            var t=source.Clone();t.Label.BackArgb=caption.ToArgb();t.Label.ForeArgb=labelInk.ToArgb();t.FieldBorderArgb=Color.FromArgb(158,184,225).ToArgb();
            foreach(var s in new[]{t.TextBox,t.ComboBox,t.DateTime}) {s.BackArgb=edit.ToArgb();s.ForeArgb=ink.ToArgb();s.PaddingLeft=s.PaddingRight=3;s.PaddingTop=s.PaddingBottom=0;}
            return t;
        });

        internal static void Apply(Control c,DisplayPreferences p,Form owner,bool settings,bool standardVoucher)
        {
            if(c.IsDisposed || c is System.Windows.Forms.Integration.ElementHost || Equals(c.Tag,"PetroX.DisplayPreview") ||
                c.Name=="displayPreview" || c.Name=="recordLayoutSources")return;
            if(c is DataGridView g){ApplyGrid(g,p,owner);return;}
            RecordTabStyle.Apply(c);
            if(c is PetroXLabeledField f)
            {
                f.ApplyPreferences(Palette(p));f.UseStandardAppearance();f.LabelOnRight=true;
                foreach(var editor in f.Inputs) AlignEditor(editor,f.Caption,p);
                if (f.LabelControl is ButtonX action) PetroXCompactButtonWindow.Apply(action);
                return;
            }
            if(c is PL.PetroXHeader)return;
            if(RecordFormLayout.IsAction(c))
            {
                if(settings && (c.Tag is int || c is Button b && b.Image!=null || c.Width<40 || string.IsNullOrWhiteSpace(c.Text)))return;
                PetroXDisplay.SetControlFont(c,PetroXDisplay.StyleFont(p.Button,FontStyle.Regular,c));
                c.Padding=p.Button.GetPadding(PetroXDisplay.DesignScaleFactor(owner));
                if(settings && c.Parent?.Name == "displayActions")
                {
                    int dpi = c.DeviceDpi;
                    c.Margin = Padding.Add(p.Button.GetMargin(PetroXDisplay.DesignScaleFactor(owner)),new Padding(Math.Max(2, 3 * dpi / 96)));
                    c.Size = new Size(TextRenderer.MeasureText(c.Text, c.Font).Width + c.Padding.Horizontal + 40 * dpi / 96,
                        Math.Max(42 * dpi / 96, c.Font.Height + c.Padding.Vertical + 10 * dpi / 96));
                }
                if(c is Button native){native.FlatStyle=FlatStyle.Flat;native.FlatAppearance.BorderSize=0;PetroXCompactStandardButtonWindow.Apply(native);}
                if(c is ButtonX dot)PetroXCompactButtonWindow.Apply(dot);
                c.Invalidate();return;
            }
            if(c is TextBoxBase || c is ComboBox || c is UpDownBase || c is DateTimePicker)
            {
                var s=c is ComboBox?p.ComboBox:c is DateTimePicker?p.DateTime:p.TextBox;
                PetroXDisplay.SetControlFont(c,PetroXDisplay.StyleFont(s,FontStyle.Regular,c));
                c.BackColor=edit;c.ForeColor=ink;
                AlignEditor(c,"",p);return;
            }
            if(c is TreeView tree)
            {
                tree.BorderStyle=BorderStyle.FixedSingle;tree.BackColor=edit;tree.ForeColor=ink;
                PetroXDisplay.SetControlFont(tree,PetroXDisplay.StyleFont(p.TextBox,FontStyle.Regular,tree));return;
            }
            if(c is Label || c is LabelX || c is CheckBox || c is RadioButton)
            {
                var style = p.Label;
                if (c is CheckBox && c.Name == "chkUser" && standardVoucher)
                {
                    style = style.Clone();
                    style.FontStyle = FontStyle.Regular;
                }
                PetroXDisplay.SetControlFont(c,PetroXDisplay.StyleFont(style,FontStyle.Regular,c));c.ForeColor=ink;
            }
            if(c is SplitContainer || c is Panel || c is GroupBox || c is TabPage)c.BackColor=RecordFormLayout.Paper;
            foreach(Control child in c.Controls.Cast<Control>().ToArray())Apply(child,p,owner,settings,standardVoucher);
        }

        private static void AlignEditor(Control c,string label,DisplayPreferences preferences)
        {
            if(c is DevComponents.DotNetBar.Controls.ComboBoxEx comboEx)
            {
                comboEx.FocusHighlightEnabled = false;
                comboEx.DisabledBackColor = edit;
            }
            if(c is DevComponents.DotNetBar.Controls.TextBoxX textEx)
                textEx.FocusHighlightEnabled = false;
            if(c is TextBoxBase || c is ComboBox)
                focusColors.GetValue(c,editor=>{
                    editor.BackColorChanged+=(s,e)=>{
                        int color = editor.BackColor.ToArgb();
                        if(color == Color.LightSkyBlue.ToArgb() || color == Color.LightGreen.ToArgb() || color == Color.Lime.ToArgb())
                            editor.BackColor=edit;
                    };
                    return new object();
                });
            if(c is ComboBox choice) RecordAccountSuggestions.Attach(choice,label);
            if(c is DateTimePicker date) PetroXDisplay.ApplyDatePreview(date,Palette(preferences).DateTime);
            if(!(c is TextBox box) || box.UseSystemPasswordChar || box.PasswordChar!='\0')return;
            NumericEditorDisplay.Attach(box,label);
            NativeAmountEditors.Attach(box,label);
            bool numeric=DisplayNumbers.IsQuantity(c.Name) || DisplayNumbers.IsQuantity(label);
            if(numeric)
            {
                box.RightToLeft=RightToLeft.No;box.TextAlign=HorizontalAlignment.Center;
                if(!box.ReadOnly && !box.Multiline)numbers.GetValue(box,b=>{
                    string previous=box.Text;
                    bool fixing=false;
                    box.TextChanged+=(s,e)=>{
                        if(fixing)return;
                        string typed=NumberBox.Normalize(box.Text);
                        if(!NativeInputState.Focused(box) || NumberBox.CanEdit(typed.StartsWith("-") || typed.StartsWith("+") ? typed.Substring(1) : typed)){previous=box.Text;return;}
                        int pos=box.SelectionStart;
                        fixing=true;try{box.Text=previous;box.SelectionStart=Math.Min(box.TextLength,pos);}finally{fixing=false;}
                    };return new object();
                });
            }
        }

        internal static void ApplyGrid(DataGridView grid,DisplayPreferences preferences,Form owner)
        {
            if (grid is RecordLedger) return;
            grids.GetValue(grid,g=>new GridPresentation(g,owner)).Style(preferences);
        }

        private static bool UsesStatementLedger(Form owner) => owner is PL.frm_MoniesCenterMenu || owner is PL.frm_ExchangeDefrent ||
            owner is PL.frm_CurrenciesExchDeffReport || owner is PL.frm_ConstLocks || owner is PL.frm_arbahLock ||
            owner is PL.frm_FoundAmounts || owner is PL.frm_MonthAmounts || owner is PL.frm_ProfessorNoteBook;

        private sealed class GridPresentation
        {
            private readonly DataGridView grid;
            private readonly Form owner;
            private readonly bool report,statement,statementLedger;
            private Font emphasizedFont;
            private readonly int originalRowHeight;
            private int appliedRowHeight;
            private readonly Dictionary<DataGridViewColumn,int> minimumWidths = new Dictionary<DataGridViewColumn,int>();
            private readonly PL.PurchaseRecordColumnWidths purchaseWidths;
            private readonly NativeGridCommands commands;
            private bool pending,styling;
            internal GridPresentation(DataGridView g,Form owner)
            {
                NativeDateGrid.Attach(g);
                grid=g;this.owner=owner;report=RecordFormLayout.IsReport(owner) || g.ReadOnly || g.EditMode==DataGridViewEditMode.EditProgrammatically;statement=owner is dataAcess.forms.frmAccountsReports;
                statementLedger = UsesStatementLedger(owner);
                if (statementLedger) grid.RowHeadersVisible = false;
                originalRowHeight=grid.RowTemplate.Height;
                if (!(owner is PL.stationSystem.frmAddAjoor && grid.Name == "dataGridView1"))
                    commands=NativeGridCommands.Attach(g,owner);
                commands?.SetResetStyle(()=>{ purchaseWidths?.ResetManual(); Style(PetroXDisplay.Current,true); });
                if(grid is DevComponents.DotNetBar.Controls.DataGridViewX themed)
                {
                    themed.PaintEnhancedSelection=false;
                    themed.HighlightSelectedColumnHeaders=false;
                    themed.UseCustomBackgroundColor=true;
                    themed.SelectAllSignVisible=false;
                }
                grid.ColumnAdded+=(s,e)=>Queue();
                grid.ColumnRemoved+=(s,e)=>minimumWidths.Remove(e.Column);
                grid.DataBindingComplete+=(s,e)=>Queue();
                grid.ColumnStateChanged+=(s,e)=>{if((e.StateChanged&DataGridViewElementStates.Visible)!=0)Queue();};
                grid.HandleCreated+=(s,e)=>Queue();
                if (owner is PL.frmSpecialBuies && grid.Name == "dgvPumps")
                {
                    purchaseWidths = new PL.PurchaseRecordColumnWidths(grid);
                    commands.Ready = () => purchaseWidths.HasBaseline(grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).ToList());
                    grid.VisibleChanged += (s,e) => { if (grid.Visible) Queue(); };
                    grid.ColumnWidthChanged += (s,e) => { if (!styling) purchaseWidths.Remember(e.Column); };
                }
                grid.CellPainting+=Paint;
                grid.CellFormatting+=(sender,args)=>
                {
                    if(args.RowIndex<0 || args.ColumnIndex<0)return;
                    bool emphasized = emphasizedFont != null && (args.CellStyle.Font?.Bold == true ||
                        GridSummaryRows.HasFinancialStyle(args.CellStyle));
                    PetroXDisplay.SetGridFont(args.CellStyle, emphasized ? emphasizedFont : grid.DefaultCellStyle.Font);
                    args.CellStyle.Padding = grid.DefaultCellStyle.Padding;
                    var column=grid.Columns[args.ColumnIndex];
                    if(!(grid.ReadOnly || column.ReadOnly) || !(column.CellTemplate is DataGridViewTextBoxCell))return;
                    string display=DisplayNumbers.CellText(args.Value,column.HeaderText);
                    if(display!=null){args.Value=display;args.FormattingApplied=true;}
                };
                grid.Paint+=(s,e)=>RecordLedger.PaintEmptyRows(grid,e.Graphics,e.ClipRectangle,grid.ClientRectangle);
            }
            private void Queue()
            {
                if(pending || styling || grid.IsDisposed || !grid.IsHandleCreated)return;
                pending=true;grid.BeginInvoke(new Action(()=>{pending=false;if(!grid.IsDisposed)Style(PetroXDisplay.Current,true);}));
            }
            internal void Style(DisplayPreferences p,bool afterLayout=false)
            {
                if(styling)return;
                if (purchaseWidths != null && !afterLayout) Queue();
                styling=true;
                try
                {
                    grid.EnableHeadersVisualStyles=false;grid.BackgroundColor=edit;grid.GridColor=Color.FromArgb(196,212,235);
                    grid.BorderStyle=BorderStyle.None;
                    grid.CellBorderStyle=statementLedger ? DataGridViewCellBorderStyle.SingleVertical : DataGridViewCellBorderStyle.Single;
                    grid.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.Single;
                    grid.RowHeadersBorderStyle=DataGridViewHeaderBorderStyle.Single;
                    var header=grid.ColumnHeadersDefaultCellStyle;header.BackColor=dataAcess.Presentation.RecordGridHeader.Fill;header.ForeColor=dataAcess.Presentation.RecordGridHeader.Ink;
                    header.Font=PetroXDisplay.StyleFont(p.GridHeader,FontStyle.Bold,grid);header.Padding=p.GridHeader.GetPadding(PetroXDisplay.DesignScaleFactor(owner));
                    var cell=grid.DefaultCellStyle;cell.ForeColor=Color.FromArgb(31,56,89);cell.BackColor=edit;cell.SelectionBackColor=Color.FromArgb(205,222,247);cell.SelectionForeColor=Color.FromArgb(8,47,93);
                    PetroXDisplay.SetGridFont(cell,PetroXDisplay.StyleFont(p.GridCell,FontStyle.Regular,grid));cell.Padding=p.GridCell.GetPadding(PetroXDisplay.DesignScaleFactor(owner));
                    if (statementLedger || owner is dataAcess.forms.frm_TrialBalance)
                        emphasizedFont = PetroXDisplay.StyleFont(p.GridCell, FontStyle.Bold, grid);
                    grid.RowsDefaultCellStyle.BackColor=edit;
                    grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(237,242,253);
                    float scale=PetroXDisplay.DesignScaleFactor(owner);
                    int rowHeight=(int)Math.Ceiling(RecordDisplay.RowHeight(p.GridCell)*scale);
                    int previousRowHeight=appliedRowHeight>0?appliedRowHeight:originalRowHeight;
                    grid.RowTemplate.MinimumHeight=rowHeight;grid.RowTemplate.Height=rowHeight;
                    if(previousRowHeight!=rowHeight && grid.AutoSizeRowsMode==DataGridViewAutoSizeRowsMode.None)
                        foreach(DataGridViewRow row in grid.Rows)
                            if(!row.IsNewRow && (row.Height==originalRowHeight || row.Height==previousRowHeight))row.Height=rowHeight;
                    appliedRowHeight=rowHeight;
                    if(grid.ColumnHeadersHeightSizeMode!=DataGridViewColumnHeadersHeightSizeMode.AutoSize)
                    {
                        int headerHeight = (int)Math.Ceiling(RecordDisplay.ColumnHeaderHeight(p.GridHeader) * scale);
                        grid.ColumnHeadersHeight = owner is PL.frm_ExchangeDefrent && grid.Columns.Count >= 9 ? 2 * headerHeight : headerHeight;
                    }
                    var visible=grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).ToList();
                    if (purchaseWidths != null && purchaseWidths.HasBaseline(visible))
                    {
                        purchaseWidths.Apply(visible,minimumWidths);
                        return;
                    }
                    foreach (var column in visible)
                    {
                        if (!minimumWidths.TryGetValue(column,out int minimum))
                            minimumWidths.Add(column,minimum=column.MinimumWidth);
                        column.MinimumWidth=Math.Max(minimum,TextRenderer.MeasureText(column.HeaderText,header.Font).Width+header.Padding.Horizontal+12);
                    }
                    if (grid.FindForm() is dataAcess.forms.frmMixTies || grid.FindForm() is dataAcess.forms.frmFirstAmounts)
                    {
                        RecordFieldBoard.ApplyJournalGridColumns(grid);
                        return;
                    }
                    if(!report)return;
                    var narrative=statement?visible.FirstOrDefault(IsNarrative):null;
                    foreach(var column in visible)
                    {
                        // Other statement columns retain their useful widths. The narrative owns the surplus.
                        if(narrative!=null && column!=narrative)
                        {
                            if(column.InheritedAutoSizeMode==DataGridViewAutoSizeColumnMode.Fill)
                            {int w=column.Width;column.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;column.Width=w;}
                        }
                        else if(!column.Frozen)
                        {
                            column.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
                        }
                    }
                    // Let the original Fill weights settle at the width of the hosted page before freezing them.
                    if (purchaseWidths != null && afterLayout && grid.Visible && visible.Count > 0)
                    {
                        purchaseWidths.Capture(visible);
                        purchaseWidths.Apply(visible,minimumWidths);
                    }
                    if(narrative!=null)
                    {
                        narrative.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;
                        if(!narrative.Frozen && visible.LastOrDefault()!=null && narrative.DisplayIndex<visible.Max(c=>c.DisplayIndex))
                            narrative.DisplayIndex=grid.Columns.Count-1;
                    }
                }
                finally{styling=false;commands?.Queue();}
            }
            private static bool IsNarrative(DataGridViewColumn c) => c.HeaderText.Trim()=="البيان" || c.Name=="البيان";
            private void Paint(object sender,DataGridViewCellPaintingEventArgs e)
            {
                // DataGridViewX raises CellPainting after it paints its Office header and marks it handled.
                if(e.RowIndex==-1 && (!e.Handled || grid is DevComponents.DotNetBar.Controls.DataGridViewX))
                {RecordLedger.PaintHeading(grid,e,true);return;}
                if(e.ColumnIndex==-1 && e.RowIndex>=0 && grid is DevComponents.DotNetBar.Controls.DataGridViewX)
                {
                    e.Paint(e.ClipBounds,e.PaintParts);
                    e.Handled=true;
                    return;
                }
                if(e.Handled || e.RowIndex<0 || e.ColumnIndex<0 || !(grid.Rows.SharedRow(e.RowIndex).Cells[e.ColumnIndex] is DataGridViewTextBoxCell))return;
                var col=grid.Columns[e.ColumnIndex];bool narrative=statement && IsNarrative(col);
                string display=narrative?Convert.ToString(e.FormattedValue):DisplayNumbers.CellText(e.Value,col.HeaderText);
                if(display==null || !narrative && display==Convert.ToString(e.FormattedValue))return;
                e.Paint(e.ClipBounds,e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
                var padding = e.CellStyle.Padding;
                Rectangle area = new Rectangle(e.CellBounds.Left + padding.Left, e.CellBounds.Top + padding.Top,
                    Math.Max(0, e.CellBounds.Width - padding.Horizontal), Math.Max(0, e.CellBounds.Height - padding.Vertical));
                bool selected=(e.State&DataGridViewElementStates.Selected)!=0;
                var flags=TextFormatFlags.NoPrefix|TextFormatFlags.PreserveGraphicsClipping;
                var alignment=e.CellStyle.Alignment;
                flags|=narrative || alignment==DataGridViewContentAlignment.MiddleRight || alignment==DataGridViewContentAlignment.TopRight || alignment==DataGridViewContentAlignment.BottomRight ? TextFormatFlags.Right|TextFormatFlags.RightToLeft : alignment==DataGridViewContentAlignment.MiddleLeft || alignment==DataGridViewContentAlignment.TopLeft || alignment==DataGridViewContentAlignment.BottomLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
                flags|=e.CellStyle.WrapMode==DataGridViewTriState.True?TextFormatFlags.WordBreak:TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis;
                TextRenderer.DrawText(e.Graphics,display,e.CellStyle.Font,area,selected?e.CellStyle.SelectionForeColor:e.CellStyle.ForeColor,flags);
                e.Handled=true;
            }
        }
    }
}
