using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace Station_System
{
    internal sealed partial class RecordFieldBoard
    {
        private readonly Slot statementList;
        private readonly PetroXPeriodField statementPeriod;
        internal int StatementPreferredWidth => statementPeriod == null ? 0 : S(266) + statementPeriod.MeasurePeriod(false).Width;

        // The common branch editor is shared by both reports. Keeping it on the current tab
        // leaves the whole adjacent column available for the account tree.
        internal void PlaceReportBranch(SuperTabControl tabs, Action measure)
        {
            Slot branch=lines.SelectMany(row=>row).FirstOrDefault(s=>s.Item.Control.Name=="cmbBranch1");
            if(branch==null)return;
            RecordFieldBoard current=this;
            Action switchBranch=()=>{
                if(tabs.IsDisposed || tabs.SelectedTab?.AttachedControl==null)return;
                var next=RecordFormLayout.Descendants(tabs.SelectedTab.AttachedControl).OfType<RecordFieldBoard>().FirstOrDefault();
                if(next==null || current==next || next.lines.Count==0)return;
                foreach(var row in current.lines)row.Remove(branch);
                int hideZeroRow=next.lines.FindIndex(row=>row.Any(s=>s.Item.Control.Name=="chkHideZero"));
                if(hideZeroRow>=0)
                    next.lines.Insert(hideZeroRow,new List<Slot>{branch});
                else
                    next.lines[0].Add(branch);
                next.Controls.Add(branch);
                current=next;
                next.PerformLayout();
                measure();
            };
            tabs.SelectedTabChanged+=(s,e)=>switchBranch();
            switchBranch();
        }

        private static readonly string[] StatementActions =
            { "btnRefresh2", "btnPrintAll2", "btnPrintOne2", "btnEditDoc", "buttonX6" };

        private int ArrangeSingleStatement(int width, bool apply)
        {
            var visible = lines.SelectMany(row => row).Where(s => s.Included).ToLookup(s => s.Item.Control.Name);
            Slot document = visible["cmbDoc"].FirstOrDefault(), currency = visible["cmbCurrency2"].FirstOrDefault();
            Slot search = visible["txtAccountName"].FirstOrDefault(), branch = visible["cmbBranch1"].FirstOrDefault();
            var period = visible["period_cmbShowType2"].FirstOrDefault();
            var balance = visible["chkWithDetials"].Concat(visible["chkWithoutBackAmount"]).ToList();
            var invoice = visible["chkInvoiceDetails"].Concat(visible["btnEditDoc2"]).ToList();
            var actions = StatementActions.SelectMany(name => visible[name]).ToList();
            int gap = S(4), rowGap = RowGap(4);
            int rightMinimum = new[] { balance, invoice }.Max(row =>
                row.Sum(s => WidthOf(s) + s.Insets.Horizontal) + Math.Max(0, row.Count - 1) * gap);
            var periodSize = period == null ? System.Drawing.Size.Empty : statementPeriod.MeasurePeriod(false);
            bool stackDates = period != null && periodSize.Width + period.Insets.Horizontal + gap + S(180) > width;
            if (stackDates) periodSize = statementPeriod.MeasurePeriod(true);
            if (period != null) rightMinimum = Math.Max(rightMinimum, periodSize.Width + period.Insets.Horizontal);
            bool stacked = width < rightMinimum + gap + S(125);
            int leftWidth = stacked ? width : Math.Min((width - gap) * 48 / 100, width - gap - rightMinimum);
            int rightX = stacked ? 0 : leftWidth + gap, rightWidth = width - rightX;

            int y = 0;
            if (stacked)
            {
                y += StatementEditorRow(document, null, y, width, 0, 0, apply);
                y += StatementEditorRow(search, null, y, width, 0, 0, apply);
                if (statementList.Included)
                {
                    int listHeight = ((ListBox)statementList.Item.Control).ItemHeight * 4 + S(4);
                    if (apply) statementList.SetBounds(0, y, width, listHeight);
                    y += listHeight + rowGap;
                }
            }
            y += StatementEditorRow(stacked ? null : document, currency, y, leftWidth, rightX, rightWidth, apply);
            y += StatementEditorRow(stacked ? null : search, branch, y, leftWidth, rightX, rightWidth, apply);

            int listTop = y;
            if (period != null)
            {
                int w = Math.Min(rightWidth, periodSize.Width + period.Insets.Horizontal);
                int h = periodSize.Height + period.Insets.Vertical;
                if (apply)
                {
                    if (statementPeriod.StackInputs != stackDates)
                    {
                        statementPeriod.StackInputs = stackDates;
                        statementPeriod.RefreshPeriod();
                    }
                    period.SetBounds(rightX + rightWidth - w, y, w, h);
                }
                y += h + rowGap;
            }
            y += PackStatementRow(balance, rightX, y, rightWidth, apply);
            y += PackStatementRow(invoice, rightX, y, rightWidth, apply);
            if (!stacked && statementList.Included)
            {
                int listHeight = Math.Max(((ListBox)statementList.Item.Control).ItemHeight + S(4), y - listTop - rowGap);
                if (apply) statementList.SetBounds(0, listTop, leftWidth, listHeight);
                y = listTop + listHeight + rowGap;
            }
            y += PackStatementRow(actions, 0, y, width, apply);
            return Math.Max(1, y - rowGap);
        }

        private int StatementEditorRow(Slot left, Slot right, int y, int leftWidth, int rightX, int rightWidth, bool apply)
        {
            int height = Math.Max(left == null ? 0 : RowHeight(left, leftWidth), right == null ? 0 : RowHeight(right, rightWidth));
            if (height == 0) return 0;
            if (apply)
            {
                left?.SetBounds(0, y, leftWidth, height);
                right?.SetBounds(rightX, y, rightWidth, height);
            }
            return height + RowGap(4);
        }

        private int PackStatementRow(List<Slot> slots,int left,int top,int width,bool apply)
        {
            int y=top,gap=S(4),rowGap=RowGap(4),index=0;
            while(index<slots.Count)
            {
                int start=index,used=0;
                while(index<slots.Count)
                {
                    int item=Math.Min(width,WidthOf(slots[index])+slots[index].Insets.Horizontal);
                    if(index>start && used+gap+item>width)break;
                    used+=item+(index==start?0:gap);index++;
                }
                int count=index-start,x=left+width;
                int extra=PetroXDisplay.Current.ButtonFillAvailableSpace && slots.Skip(start).Take(count).All(s=>RecordFormLayout.IsAction(s.Item.Control)) ? width-used:0;
                int h=0;
                for(int i=0;i<count;i++)
                {
                    var slot=slots[start+i];
                    int w=Math.Min(width,WidthOf(slot)+slot.Insets.Horizontal)+extra*(i+1)/count-extra*i/count;
                    h=Math.Max(h,HeightOf(slot,w)+slot.Insets.Vertical);
                }
                for(int i=0;i<count;i++)
                {
                    var slot=slots[start+i];
                    int w=Math.Min(width,WidthOf(slot)+slot.Insets.Horizontal)+extra*(i+1)/count-extra*i/count;
                    x-=w;if(apply)slot.SetBounds(x,y,w,h);x-=gap;
                }
                y+=h+rowGap;
            }
            return y-top;
        }
    }
}
