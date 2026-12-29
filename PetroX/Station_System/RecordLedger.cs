using System;
using System.Drawing;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Presentation;
using DevComponents.DotNetBar.Controls;

namespace Station_System
{
    // Keep the native bound cells and their editing controls. Formatting here is paint-only
    // because the daily sales posting code also reads the cells' FormattedValue.
    internal sealed class RecordLedger : DataGridViewX
    {
        private Font headerFont, rowFont;
        private bool measuringRenderedText;
        private readonly NativeGridCommands commands;
        private static Color ColorOf(string hex) => ColorTranslator.FromHtml(hex);

        internal RecordLedger(string name, Form owner)
        {
            Name=name;
            NativeDateGrid.Attach(this);
            PaintEnhancedSelection=false;
            EditingControlShowing+=(sender,args)=>
            {
                if(args.Control is DataGridViewTextBoxEditingControl editor) NumericEditorDisplay.AttachGrid(editor,this);
            };
            BindingContext=new BindingContext();
            RightToLeft=RightToLeft.Yes;
            Dock=DockStyle.Fill;
            RowHeadersVisible=false;
            AllowUserToDeleteRows=false;
            AllowUserToResizeRows=false;
            AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            EnableHeadersVisualStyles=false;
            BorderStyle=BorderStyle.None;
            CellBorderStyle=DataGridViewCellBorderStyle.Single;
            ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.Single;
            GridColor=ColorOf("#C4D4EB");
            BackgroundColor=ColorOf("#F8FAFE");
            DefaultCellStyle.BackColor=BackgroundColor;
            AlternatingRowsDefaultCellStyle.BackColor=ColorOf("#EDF2FD");
            DefaultCellStyle.ForeColor=ColorOf("#1F3859");
            DefaultCellStyle.SelectionBackColor=ColorOf("#CDDEF7");
            DefaultCellStyle.SelectionForeColor=ColorOf("#082F5D");
            DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
            ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
            ColumnHeadersDefaultCellStyle.ForeColor=RecordGridHeader.Ink;
            ColumnHeadersDefaultCellStyle.BackColor=RecordGridHeader.Fill;
            ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;
            ColumnAdded+=(s,e)=>SizeColumn(e.Column);
            commands=NativeGridCommands.Attach(this,owner);
        }

        internal void ApplyDisplay(DisplayPreferences prefs)
        {
            float scale=DeviceDpi/96f;
            var header=prefs.GridHeader;
            var cell=prefs.GridCell;
            var previousHeader=headerFont;
            var previousRow=rowFont;
            headerFont=new Font(header.FontFamily,header.FontSize,FontStyle.Bold);
            rowFont=cell.CreateFont();
            ColumnHeadersDefaultCellStyle.Font=headerFont;
            DefaultCellStyle.Font=rowFont;
            previousHeader?.Dispose();
            previousRow?.Dispose();
            ColumnHeadersDefaultCellStyle.Padding=header.GetPadding(scale);
            DefaultCellStyle.Padding=cell.GetPadding(scale);
            ColumnHeadersHeight=Math.Max((int)Math.Ceiling(33*scale),headerFont.Height+ColumnHeadersDefaultCellStyle.Padding.Vertical+4);
            int rowHeight = Math.Max((int)Math.Ceiling(27*scale),rowFont.Height+DefaultCellStyle.Padding.Vertical+4);
            if (RowTemplate.Height != rowHeight)
            {
                RowTemplate.Height = rowHeight;
                foreach (DataGridViewRow row in Rows) row.Height = rowHeight;
            }
            foreach(DataGridViewColumn column in Columns) SizeColumn(column);
            commands.Queue();
            Invalidate();
        }

        private void SizeColumn(DataGridViewColumn column)
        {
            int width=TextRenderer.MeasureText(column.HeaderText,ColumnHeadersDefaultCellStyle.Font ?? Font).Width;
            column.MinimumWidth=Math.Max(62*DeviceDpi/96,width+ColumnHeadersDefaultCellStyle.Padding.Horizontal+12);
        }

        protected override void OnCellFormatting(DataGridViewCellFormattingEventArgs e)
        {
            base.OnCellFormatting(e);
            if (measuringRenderedText && e.ColumnIndex >= 0)
            {
                string display = DisplayNumbers.CellText(e.Value, Columns[e.ColumnIndex].HeaderText);
                if (display != null)
                {
                    e.Value = display;
                    e.FormattingApplied = true;
                }
            }
            if (rowFont == null) return;
            PetroXDisplay.SetGridFont(e.CellStyle, rowFont);
            e.CellStyle.Padding = DefaultCellStyle.Padding;
        }

        internal void ResizeToRenderedText(DataGridViewColumn column)
        {
            measuringRenderedText = true;
            try { AutoResizeColumn(column.Index, DataGridViewAutoSizeColumnMode.AllCellsExceptHeader); }
            finally { measuringRenderedText = false; }
        }

        protected override void PaintBackground(Graphics graphics,Rectangle clip,Rectangle bounds)
        {
            base.PaintBackground(graphics,clip,bounds);
            PaintEmptyRows(this,graphics,clip,bounds);
        }

        internal static void PaintEmptyRows(DataGridView grid,Graphics graphics,Rectangle clip,Rectangle bounds)
        {
            if(grid==null || graphics==null || bounds.Width<=0 || bounds.Height<=0)return;
            var paint=Rectangle.Intersect(bounds,clip);
            if(paint.Width<=0 || paint.Height<=0)return;
            Color background=OpaqueColor(grid.RowsDefaultCellStyle.BackColor,
                OpaqueColor(grid.DefaultCellStyle.BackColor,
                OpaqueColor(grid.BackgroundColor,SystemColors.Window)));
            Color alternate=OpaqueColor(grid.AlternatingRowsDefaultCellStyle.BackColor,background);
            int bodyTop=Math.Max(bounds.Top,grid.ColumnHeadersHeight);
            if(bodyTop<paint.Bottom)
            {
                int dataLeft=bounds.Left+(grid.RowHeadersVisible && grid.RightToLeft!=RightToLeft.Yes ? grid.RowHeadersWidth : 0);
                int dataRight=bounds.Right-(grid.RowHeadersVisible && grid.RightToLeft==RightToLeft.Yes ? grid.RowHeadersWidth : 0);
                int first=bounds.Right,last=bounds.Left;
                foreach(DataGridViewColumn column in grid.Columns)
                {
                    if(!column.Visible) continue;
                    var rect=grid.GetColumnDisplayRectangle(column.Index,false);
                    if(rect.Width<=0)continue;
                    first=Math.Min(first,rect.Left);
                    last=Math.Max(last,rect.Right);
                }
                using(var baseBrush=new SolidBrush(background))
                {
                    int left= Math.Max(dataLeft,paint.Left),leftEnd=Math.Min(first,paint.Right);
                    if(first>dataLeft && leftEnd>left)
                        graphics.FillRectangle(baseBrush,Rectangle.FromLTRB(left,bodyTop,leftEnd,paint.Bottom));
                    int right=Math.Max(last,paint.Left),rightEnd=Math.Min(dataRight,paint.Right);
                    if(last<dataRight && rightEnd>right)
                        graphics.FillRectangle(baseBrush,Rectangle.FromLTRB(right,bodyTop,rightEnd,paint.Bottom));
                }
            }
            if(grid.Rows.Count>0 && !grid.Rows[grid.Rows.Count-1].Displayed)return;
            DataGridViewRow lastRow=grid.Rows.Count==0 ? null : grid.Rows[grid.Rows.Count-1];
            int y=lastRow==null ? grid.ColumnHeadersHeight : grid.GetRowDisplayRectangle(lastRow.Index,false).Bottom;
            int height=lastRow==null ? grid.RowTemplate.Height : lastRow.Height;
            if(height<1)height=grid.RowTemplate.Height;
            if(y<0 || height<1 || y>=paint.Bottom)return;
            int top=Math.Max(y,paint.Top);
            using(var baseBrush=new SolidBrush(background))
            using(var stripe=new SolidBrush(alternate))
            using(var rule=new Pen(grid.GridColor))
            {
                graphics.FillRectangle(baseBrush,Rectangle.FromLTRB(paint.Left,top,paint.Right,paint.Bottom));
                int firstStripe=y+(grid.Rows.Count%2==0 ? height : 0);
                for(int stripeTop=firstStripe;stripeTop<paint.Bottom;stripeTop+=height*2)
                {
                    int clippedTop=Math.Max(stripeTop,paint.Top);
                    int clippedBottom=Math.Min(stripeTop+height,paint.Bottom);
                    if(clippedBottom>clippedTop)
                        graphics.FillRectangle(stripe,Rectangle.FromLTRB(paint.Left,clippedTop,paint.Right,clippedBottom));
                }
                foreach(DataGridViewColumn column in grid.Columns)
                {
                    if(!column.Visible) continue;
                    var rect=grid.GetColumnDisplayRectangle(column.Index,false);
                    if(rect.Width>0 && rect.Left>=paint.Left && rect.Left<paint.Right)
                        graphics.DrawLine(rule,rect.Left,y,rect.Left,paint.Bottom);
                }
            }
        }

        private static Color OpaqueColor(Color value,Color fallback)
        { return value.IsEmpty || value.A<255 ? fallback : value; }

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            if(e.ColumnIndex>=0 && e.RowIndex==-1)
            {
                PaintHeading(this,e);
                return;
            }
            base.OnCellPainting(e);
            if(e.Handled || e.ColumnIndex<0) return;
            var formatted=DisplayNumbers.CellText(e.Value,Columns[e.ColumnIndex].HeaderText);
            if(formatted==null || Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell) return;
            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            var pad=e.CellStyle.Padding;
            var bounds=Rectangle.FromLTRB(e.CellBounds.Left+pad.Left,e.CellBounds.Top+pad.Top,e.CellBounds.Right-pad.Right,e.CellBounds.Bottom-pad.Bottom);
            bool selected=(e.State & DataGridViewElementStates.Selected)!=0;
            TextRenderer.DrawText(e.Graphics,formatted,e.CellStyle.Font,bounds,selected ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor,
                TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.PreserveGraphicsClipping);
            e.Handled=true;
        }

        internal static void PaintHeading(DataGridView grid,DataGridViewCellPaintingEventArgs e,bool showSort=false)
        {
            if(e.CellBounds.Width<=0 || e.CellBounds.Height<=0)return;
            RecordGridHeader.PaintFace(e.Graphics,e.CellBounds);
            var inset=e.CellStyle.Padding;
            var label=Rectangle.FromLTRB(e.CellBounds.Left+inset.Left,e.CellBounds.Top+inset.Top,e.CellBounds.Right-inset.Right,e.CellBounds.Bottom-inset.Bottom);
            if (showSort && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection != SortOrder.None)
            {
                int radius=Math.Max(3,grid.DeviceDpi*3/96);
                int x=grid.RightToLeft==RightToLeft.Yes ? label.Left+radius+2 : label.Right-radius-2;
                int y=label.Top+label.Height/2;
                int dy=grid.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection==SortOrder.Ascending ? radius : -radius;
                using(var brush=new SolidBrush(grid.ColumnHeadersDefaultCellStyle.ForeColor))
                    e.Graphics.FillPolygon(brush,new[]{new Point(x-radius,y+dy),new Point(x+radius,y+dy),new Point(x,y-dy)});
                if(grid.RightToLeft==RightToLeft.Yes)label.X+=2*radius+4;
                label.Width=Math.Max(1,label.Width-2*radius-4);
            }
            TextRenderer.DrawText(e.Graphics,Convert.ToString(e.FormattedValue),e.CellStyle.Font,label,grid.ColumnHeadersDefaultCellStyle.ForeColor,
                TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.RightToLeft|TextFormatFlags.EndEllipsis|TextFormatFlags.PreserveGraphicsClipping);
            e.Handled=true;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if(disposing) { headerFont?.Dispose(); rowFont?.Dispose(); }
        }
    }
}
