using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFormLayout
    {
        private readonly bool popupGrid;
        private readonly Size originalClient;
        private readonly List<List<RecordFieldBoard.Item>> popupRows = new List<List<RecordFieldBoard.Item>>();
        private readonly RecordFieldBoard popupActions;
        private Size lastPopupRequest;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd,int message,IntPtr wParam,IntPtr lParam);

        private static void DragPopup(Form owner)
        {
            const int nonClientLeftButtonDown=0xA1, captionHit=2;
            ReleaseCapture();
            SendMessage(owner.Handle,nonClientLeftButtonDown,new IntPtr(captionHit),IntPtr.Zero);
        }

        // Menu commands also prepare their form before attaching it to the MDI tab.
        private static bool IsPopup(Form owner) => owner.TopLevel && !owner.IsMdiChild &&
            (owner.Modal || owner.Owner != null || Application.OpenForms.Cast<Form>().Contains(owner));

        private RecordFieldBoard ExtractPopupContent(List<RecordFieldBoard.Item> items)
        {
            var actions = items.Where(i => IsAction(i.Control)).ToList();
            var panes = items.Where(i => i.Control is DataGridView || i.Control is TreeView ||
                IsTab(i.Control) && Descendants(i.Control).Any(c => c is DataGridView)).OrderBy(i => i.Design.Top).ToList();
            foreach (var pane in panes)
            {
                var row = popupRows.LastOrDefault();
                if (row == null || pane.Design.Top >= row.Min(i => i.Design.Bottom) - S(2))
                    popupRows.Add(row = new List<RecordFieldBoard.Item>());
                row.Add(pane);
                var control = pane.Control;
                control.Dock = DockStyle.None;
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                Controls.Add(control);
                foreach (var grid in (control is DataGridView direct ? new[] {direct} : Descendants(control).OfType<DataGridView>()))
                {
                    grid.ColumnAdded += (s,e) => RequestMeasure();
                    grid.DataBindingComplete += (s,e) => RequestMeasure();
                }
            }
            foreach (var row in popupRows) row.Sort((a,b) => a.Design.Left.CompareTo(b.Design.Left));
            items.RemoveAll(i => actions.Contains(i) || panes.Contains(i));
            return new RecordFieldBoard(this, actions, singleRow:true);
        }

        private int PopupPaneWidth(RecordFieldBoard.Item pane)
        {
            if (pane.Control is DataGridView grid) return PopupGridWidth(grid);
            return Descendants(pane.Control).OfType<DataGridView>().Select(PopupGridWidth)
                .DefaultIfEmpty(Math.Max(S(180),pane.Design.Width)).Max();
        }

        private int PopupGridWidth(DataGridView grid)
        {
            int width = grid.RowHeadersVisible ? grid.RowHeadersWidth : 0;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible) continue;
                var header = grid.ColumnHeadersDefaultCellStyle;
                int captionWidth = TextRenderer.MeasureText(column.HeaderText,header.Font ?? grid.Font).Width + header.Padding.Horizontal + S(18);
                width += Math.Max(captionWidth, Math.Max(column.MinimumWidth,
                    column.InheritedAutoSizeMode == DataGridViewAutoSizeColumnMode.Fill ? S(96) : column.Width));
            }
            return width + SystemInformation.VerticalScrollBarWidth + S(2);
        }

        private void ArrangeGridPopup(int titleHeight)
        {
            int pad = S(4);
            int rowWidth = popupRows.Select(row => row.Where(i=>!IsPopupTotal(i.Control)).Sum(PopupPaneWidth) + (row.Count-1)*pad).DefaultIfEmpty(0).Max();
            if (intact != null)
                rowWidth=Descendants(intact).OfType<DataGridView>().Select(PopupGridWidth).DefaultIfEmpty(0).Max();
            int width = Math.Max(originalClient.Width,Math.Max(rowWidth,Math.Max(board?.DialogWidth ?? 0,popupActions?.DialogWidth ?? 0))+2*pad);
            var work = PetroXDpi.DialogWorkArea(form);
            int inner = Math.Max(1,Math.Min(width,work.Width-(form.Width-form.ClientSize.Width))-2*pad);
            int filters = board != null && board.Controls.Count != 0 ? board.HeightFor(inner)+pad : 0;
            int footer = popupActions != null && popupActions.Controls.Count != 0 ? popupActions.HeightFor(inner)+pad : 0;
            int bodyHeight = popupRows.Sum(row => row.Max(i => PopupPaneHeight(i.Control)) + pad);
            var desired = new Size(width,Math.Max(originalClient.Height,titleHeight+filters+footer+bodyHeight+2*pad));
            if (desired != lastPopupRequest && form.WindowState == FormWindowState.Normal)
            {
                lastPopupRequest = desired;
                PetroXDpi.SetDialogClientSize(form,desired,work);
            }
            int w=form.ClientSize.Width, h=form.ClientSize.Height;
            inner=Math.Max(1,w-2*pad);
            AutoScroll=false;
            viewport.AutoScroll=false;
            cardBounds=new Rectangle(0,0,w,h);
            ledgerBounds=Rectangle.Empty;
            titleHost.SetBounds(0,0,w,titleHeight);
            if (intact != null)
            {
                viewport.SetBounds(pad,titleHeight+pad,inner,Math.Max(1,h-titleHeight-2*pad));
                fields.Size=viewport.ClientSize;
                return;
            }
            filters=board.Controls.Count==0 ? 0 : board.HeightFor(inner);
            footer=popupActions.Controls.Count==0 ? 0 : popupActions.HeightFor(inner);
            int y=titleHeight+pad;
            viewport.SetBounds(pad,y,inner,filters);
            fields.Size=board.Size=new Size(inner,filters);
            if(filters>0)y+=filters+pad;
            popupActions.SetBounds(pad,h-pad-footer,inner,footer);
            int remaining=Math.Max(1,popupActions.Top-y-(footer>0?pad:0));
            // A header-only totals strip stays directly below its editable records.
            int flexible=popupRows.Count(row => row.Any(i => !IsPopupTotal(i.Control)));
            int fixedHeight=popupRows.Where(row => row.All(i => IsPopupTotal(i.Control))).Sum(row => row.Max(i => PopupPaneHeight(i.Control)));
            int extra=Math.Max(flexible,remaining-fixedHeight-Math.Max(0,popupRows.Count-1)*pad);
            foreach(var row in popupRows)
            {
                int height;
                if(row.All(i=>IsPopupTotal(i.Control))) height=row.Max(i=>PopupPaneHeight(i.Control));
                else { height=extra/flexible; extra-=height; flexible--; }
                var widths=row.Select(PopupPaneWidth).ToArray();
                int required=widths.Sum();
                int usable=Math.Max(row.Count,inner-(row.Count-1)*pad);
                int x=pad;
                for(int i=0;i<row.Count;i++)
                {
                    int widthForPane=i==row.Count-1 ? inner+pad-x :
                        usable>=required ? widths[i]+(usable-required)/row.Count : (int)((long)usable*widths[i]/required);
                    row[i].Control.SetBounds(x,y,Math.Max(1,widthForPane),height);
                    x+=widthForPane+pad;
                }
                y+=height+pad;
            }
        }

        private bool IsPopupTotal(Control c) => form is PL.stationSystem.frmAddAjoor && c.Name=="dataGridView1";

        private int PopupPaneHeight(Control pane)
        {
            if (!(pane is DataGridView grid)) return S(190);
            if (IsPopupTotal(grid)) return grid.ColumnHeadersHeight+S(2);
            return grid.ColumnHeadersHeight + Math.Min(12,Math.Max(6,grid.Rows.Count)) * grid.RowTemplate.Height + S(2);
        }
    }
}
