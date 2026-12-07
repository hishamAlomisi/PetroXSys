using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using dataAcess.Presentation;

namespace Station_System
{
    internal sealed partial class RecordFieldBoard
    {
        private Panel commandViewport, commandRow;
        private List<Slot> commands;
        private Slot handler, memo, period, userFilter;
        private Slot documentNumber, voucherAmount;
        private bool alignVoucherFooter;
        internal bool IsVoucher => commandViewport != null;

        internal static bool HasVoucherCommands(List<Item> items)
        {
            var actions = items.Where(i => RecordFormLayout.IsAction(i.Control)).ToList();
            if (!items.Any(i => i.Control is PetroXPeriodField) || !actions.Any(i => Kind(i.Control) == "edit")) return false;
            // A purchase invoice has two independent command sets, one for the header and one for its lines.
            return actions.Count(i => Kind(i.Control) == "edit") == 1 &&
                actions.Any(i => Kind(i.Control) == "add" || Kind(i.Control) == "new");
        }

        internal int TabColumnRight(Control anchor)
        {
            int edge = anchor.Right;
            if (anchor is Slot slot && IsVoucher)
            {
                if (purchaseRows != null)
                {
                    if (slot == invoiceDate || slot == feeAccount) edge = purchaseRows[0][2].Right;
                    if (slot == memo) edge = purchaseRows[0][0].Right;
                }
                else if (Caption(slot.Item.Control) == "العملة")
                {
                    var amount = lines.SelectMany(row => row).FirstOrDefault(s => Caption(s.Item.Control) == "المبلغ" && s.Top == slot.Top);
                    if (amount != null) edge = amount.Right;
                }
            }
            // A narrow editor can share one logical column with a sibling on the same row.
            // Use its containing field width from the other rows, ignoring full-width headings.
            if (edge == anchor.Right && anchor.Width < ClientSize.Width / 2)
            {
                var peers = lines.SelectMany(row => row).Where(s => s.Visible && s.Top != anchor.Top &&
                    s.Item.Control is PetroXLabeledField && !(s.Item.Control is PetroXPeriodField) &&
                    s.Width <= (ClientSize.Width + S(6)) / 2);
                var enclosing = peers.Where(s => s.Left <= anchor.Left + S(2) && s.Right >= anchor.Right - S(2))
                    .OrderBy(s => s.Width).FirstOrDefault();
                if (enclosing != null) edge = enclosing.Right;
            }
            return PointToScreen(new Point(edge,0)).X;
        }

        private static string Kind(Control c) => PL.PetroXIcons.ButtonKind(c.Name,c.Text);
        private static string Caption(Control c) => (c.Text ?? "").Replace("ـ","").Trim(' ',':');
        private static bool IsMemo(Control c) => c is PetroXLabeledField && Caption(c).Contains("ملاحظ");
        private static bool IsHandler(Control c) => c is PetroXLabeledField && Caption(c).Contains("مناولة");
        private static int CommandOrder(Slot s)
        {
            string kind = Kind(s.Item.Control);
            switch (kind)
            {
                case "new": return 0;
                case "add": case "save": return 1;
                case "delete": return 2;
                case "edit": return 3;
                case "refresh": return 4;
                case "print": return 5;
                case "search": return 6;
                case "exit": return 9;
                default: return 7;
            }
        }
        // Some old layouts keep a note label beside a row-spanning textbox instead of pairing them.
        private static void PairNotes(List<Item> items)
        {
            foreach (var note in items.Where(i => i.Control is TextBoxBase text &&
                (text.Name.IndexOf("note",StringComparison.OrdinalIgnoreCase)>=0 || text.Multiline && text.Name.IndexOf("desc",StringComparison.OrdinalIgnoreCase)>=0)).ToArray())
            {
                var label = items.Where(i => (i.Control is Label || i.Control is DevComponents.DotNetBar.LabelX) &&
                    Caption(i.Control).Contains("ملاحظ") && i.Control.Parent == note.Control.Parent &&
                    i.Design.Top < note.Design.Bottom && i.Design.Bottom > note.Design.Top)
                    .OrderBy(i => Math.Min(Math.Abs(i.Design.Right-note.Design.Left),Math.Abs(i.Design.Left-note.Design.Right))).FirstOrDefault();
                if (label == null) continue;
                var field = new PetroXTextField(label.Control,new[]{note.Control}) {Name="field_"+note.Control.Name};
                note.Design = Rectangle.Union(note.Design,label.Design);
                note.Control = field;
                items.Remove(label);
            }
        }

        private void InitializeVoucher()
        {
            var slots = lines.SelectMany(line => line).ToList();
            foreach (var date in slots.Select(s=>s.Item.Control).OfType<PetroXLabeledField>().SelectMany(f=>f.Inputs).OfType<DateTimePicker>())
            {
                date.RightToLeft=RightToLeft.No;
                date.RightToLeftLayout=false;
                date.Format=DateTimePickerFormat.Custom;
                date.CustomFormat="dd/MM/yyyy";
            }
            handler = slots.FirstOrDefault(s => IsHandler(s.Item.Control));
            memo = slots.LastOrDefault(s => IsMemo(s.Item.Control));
            period = slots.First(s => s.Item.Control is PetroXPeriodField);
            documentNumber = slots.FirstOrDefault(s => s.Item.Control is PetroXLabeledField && Caption(s.Item.Control) == "رقم السند");
            voucherAmount = slots.FirstOrDefault(s => s.Item.Control is PetroXLabeledField && Caption(s.Item.Control) == "المبلغ");
            if (slots.Any(s => s.Item.Control.Name == "field_txtPreviousNetPrice"))
                InitializePurchaseRows(slots);
            alignVoucherFooter = purchaseRows == null && memo != null && (documentNumber == null || voucherAmount == null);
            userFilter = slots.FirstOrDefault(s => s.Item.Control is CheckBox && Caption(s.Item.Control).Contains("المستخدم"));
            if (page.UsesStandardVoucherLayout && userFilter?.Item.Control is CheckBox checkBox)
            {
                checkBox.AutoSize = false;
                checkBox.RightToLeft = RightToLeft.Yes;
                checkBox.UseCompatibleTextRendering = false;
                checkBox.TextAlign = ContentAlignment.MiddleLeft;
                checkBox.CheckAlign = ContentAlignment.MiddleLeft;
                checkBox.TextChanged += (s,e) => page.RequestMeasure();
                checkBox.FontChanged += (s,e) => page.RequestMeasure();
            }
            var filter = (PetroXPeriodField)period.Item.Control;
            filter.StackInputs = false;
            if (alignVoucherFooter) filter.SizeToWidestMode = true;
            filter.RefreshPeriod();
            if (page.UsesStandardVoucherLayout)
                filter.SizeChanged += (s,e) => page.RequestMeasure();
            if (handler?.Item.Control is PetroXLabeledField hand && hand.InputControl is TextBoxBase handText)
            {
                handText.Multiline = false;
                handText.Height = handText.PreferredHeight;
            }
            if (memo?.Item.Control is PetroXLabeledField note && note.InputControl is TextBoxBase noteText)
            {
                noteText.Multiline = true;
                memo.FillHeight = true;
            }
            foreach (var field in slots.Select(s => s.Item.Control).OfType<PetroXLabeledField>())
                field.UseVoucherAppearance(page.UsesStandardVoucherLayout || purchaseRows != null && field == filter);
            commands = slots.Where(s => RecordFormLayout.IsAction(s.Item.Control) || s.Item.Control.Name=="lblPage").ToList();
            // Directional page commands must keep their original order around the page counter.
            if (!commands.Any(s => s.Item.Control.Name=="lblPage"))
                commands = commands.OrderBy(CommandOrder).ToList();
            InstallCommandRow();
        }

        private void InstallCommandRow()
        {
            commandViewport = new Panel {Name="voucherActions",AutoScroll=true,TabStop=false,RightToLeft=RightToLeft.No,BackColor=RecordFormLayout.Paper};
            commandRow = new Panel {TabStop=false,BackColor=RecordFormLayout.Paper};
            commandViewport.Controls.Add(commandRow);
            Paint += (s,e) => {
                if (purchaseRows != null && invoiceDivider > 0)
                    using (var pen = new Pen(Color.FromArgb(158,174,194)))
                        e.Graphics.DrawLine(pen,0,invoiceDivider,ClientSize.Width,invoiceDivider);
                if(commandViewport.Top>2)
                    using(var pen=new Pen(Color.FromArgb(194,211,233)))
                    {
                        int divider = commandViewport.Top - (page.UsesStandardVoucherLayout ? RecordFormLayout.VoucherPixels(7) : S(5));
                        e.Graphics.DrawLine(pen,0,divider,ClientSize.Width,divider);
                    }
            };
            foreach (var slot in commands) commandRow.Controls.Add(slot);
            Controls.Add(commandViewport);
        }

        private int CommandWidth(Slot slot)
        {
            var c=slot.Item.Control;
            if(string.IsNullOrWhiteSpace(c.Text)) return S(34)+slot.Insets.Horizontal;
            return TextRenderer.MeasureText(c.Text,c.Font).Width+c.Padding.Horizontal+
                (RecordFormLayout.IsAction(c)?S(35):S(6))+slot.Insets.Horizontal;
        }
        private int VoucherWidth()
        {
            var active=commands.Where(s=>s.Included).ToList();
            int fieldsWidth = page.UsesStandardVoucherLayout ? RecordFormLayout.VoucherPixels(580) :
                purchaseRows == null ? S(840) : PurchaseFieldsWidth();
            int gap = page.UsesStandardVoucherLayout ? RecordFormLayout.VoucherPixels(4) : S(4);
            return Math.Max(fieldsWidth,active.Sum(CommandWidth)+Math.Max(0,active.Count-1)*gap);
        }

        internal int MinimumReceiptCardWidth(DisplayPreferences prefs)
        {
            if (stationEntryRight != null)
                return IdealWidth + 2 * RecordFormLayout.VoucherPixels(RecordPage.CardContentMargin.Left + 1);
            bool hasUser = userFilter != null && userFilter.Included;
            double checks = hasUser ? RecordDisplay.FilterCheckboxWidth(prefs.Label, userFilter.Item.Control.Text, 16) : 0;
            double filterMinimum = period != null && period.Included ? RecordDisplay.InlineFilterContentWidth(prefs, checks) + 2 : 0;
            int filterWidth = period != null && period.Included ? WidthOf(period) + period.Insets.Horizontal : 0;
            int checkboxWidth = hasUser ? ReceiptUserFilterWidth() : 0;
            int filterGap = filterWidth > 0 && checkboxWidth > 0 ? RecordFormLayout.VoucherPixels(8) : 0;
            int details = Math.Max(RecordFormLayout.VoucherPixels(Math.Max(VoucherLayout.PreferredDetailsWidth,filterMinimum)),
                filterWidth + checkboxWidth + filterGap);
            int measured = alignVoucherFooter
                ? 2 * details + RecordFormLayout.VoucherPixels(VoucherLayout.AmountRowGap)
                : details + ReceiptEntriesWidth(prefs) + RecordFormLayout.VoucherPixels(VoucherLayout.ColumnGap);
            return Math.Max(measured,IdealWidth) + 2 * RecordFormLayout.VoucherPixels(RecordPage.CardContentMargin.Left + 1);
        }

        private int ReceiptEntriesWidth(DisplayPreferences prefs)
        {
            var entries = lines.SelectMany(row => row).Where(slot => slot != handler && slot != period && slot.Included)
                .Select(slot => slot.Item.Control).OfType<PetroXLabeledField>()
                .Where(field => !(field.InputControl is DateTimePicker) && Caption(field) != "الفرع" && Caption(field) != "رقم السند").ToArray();
            var amount = entries.FirstOrDefault(field => Caption(field) == "المبلغ");
            int caption = entries.Where(field => Caption(field) != "العملة")
                .Select(field => RecordFormLayout.VoucherPixels(RecordDisplay.CaptionWidth(prefs.Label,field.Caption))).DefaultIfEmpty(0).Max();
            return amount?.ReceiptMoneyWidth(caption) ?? RecordFormLayout.VoucherPixels(2 * VoucherLayout.MoneyEditorWidth + VoucherLayout.AmountRowGap) + 2 * caption;
        }

        private int ReceiptUserFilterWidth() => userFilter.Item.Control.GetPreferredSize(Size.Empty).Width + RecordFormLayout.VoucherPixels(3);

        private int ArrangeCommands(int y,int width,bool apply)
        {
            var active=commands.Where(s=>s.Included).ToList();
            if(active.Count==0) return y;
            if (page.UsesStandardVoucherLayout) return ArrangeReceiptCommands(active,y,width,apply);
            int gap=S(4), h=active.Max(s=>HeightOf(s,CommandWidth(s))+s.Insets.Vertical);
            var widths=active.Select(CommandWidth).ToArray();
            int total=widths.Sum()+gap*(widths.Length-1), canvas=Math.Max(width,total);
            int extra=purchaseRows != null || PetroXDisplay.Current.ButtonFillAvailableSpace ? canvas-total : 0;
            if(apply)
            {
                int bar=canvas>width?SystemInformation.HorizontalScrollBarHeight:0;
                commandViewport.SetBounds(0,y+S(6),width,h+bar);
                commandRow.Size=new Size(canvas,h);
                int x=canvas;
                for(int i=0;i<active.Count;i++)
                {
                    int w=widths[i]+extra*(i+1)/active.Count-extra*i/active.Count;
                    x-=w;active[i].SetBounds(x,0,w,h);x-=gap;
                }
            }
            return y+S(6)+h+(canvas>width?SystemInformation.HorizontalScrollBarHeight:0);
        }

        private int ArrangeReceiptCommands(List<Slot> active, int y, int width, bool apply)
        {
            var prefs = PetroXDisplay.Current;
            int gap = RecordFormLayout.VoucherPixels(4);
            int top = y + RecordFormLayout.VoucherPixels(14);
            int height = RecordFormLayout.VoucherPixels(RecordDisplay.ActionHeight(prefs.Button)) + active.Max(s => s.Insets.Vertical);
            if (apply)
            {
                var weights = active.Select(s => Kind(s.Item.Control) == "print" ? 1.35 : 1).ToArray();
                var widths = active.Select(CommandWidth).ToArray();
                int canvas = Math.Max(width, widths.Sum() + gap * (active.Count - 1));
                commandViewport.SetBounds(0, top, width, height);
                commandRow.Size = new Size(canvas, height);
                if (prefs.ButtonFillAvailableSpace)
                {
                    int remaining = canvas - gap * (active.Count - 1);
                    double remainingWeight = weights.Sum();
                    var proportional = Enumerable.Range(0, active.Count).OrderByDescending(i => widths[i] / weights[i]);
                    foreach (int index in proportional)
                    {
                        widths[index] = Math.Max(widths[index], (int)Math.Round(remaining * weights[index] / remainingWeight));
                        remaining -= widths[index];
                        remainingWeight -= weights[index];
                    }
                }
                int x = canvas;
                for (int i = 0; i < active.Count; i++)
                {
                    x -= widths[i];
                    active[i].SetBounds(x, 0, widths[i], height);
                    x -= gap;
                }
            }
            return top + height;
        }

        private int RowHeight(Slot slot,int width)
        {
            if (!page.UsesStandardVoucherLayout || !(slot.Item.Control is PetroXLabeledField field))
                return HeightOf(slot,width)+slot.Insets.Vertical;
            var prefs = PetroXDisplay.Current;
            var editor = field.InputControl is DateTimePicker ? prefs.DateTime : field.InputControl is ComboBox ? prefs.ComboBox : prefs.TextBox;
            double preferred = RecordDisplay.FieldHeight(prefs.Label, editor);
            if (field is PetroXPeriodField) preferred = Math.Max(preferred, 28);
            // Native combo boxes can retain their item height after the field is arranged.
            int frameInset = field.Inputs.Any(input => input is ComboBox) ? 1 : 2;
            int natural = slot == memo ? 0 : field.MinimumFieldHeight - frameInset;
            return Math.Max(RecordFormLayout.VoucherPixels(preferred), natural + slot.Insets.Vertical);
        }
        private int ArrangeVoucher(int width,bool apply)
        {
            if (purchaseRows != null) return ArrangePurchase(width,apply);
            bool matchReceipt = page.UsesStandardVoucherLayout;
            int gap = matchReceipt ? RecordFormLayout.VoucherPixels(VoucherLayout.AmountRowGap) : S(5);
            int rowGap = matchReceipt ? RecordFormLayout.VoucherPixels(2.5) : RowGap(5);
            int middleGap = alignVoucherFooter ? gap : matchReceipt ? RecordFormLayout.VoucherPixels(VoucherLayout.ColumnGap) : S(12);
            int fieldWidth = Math.Max(2, width - middleGap);
            int leftWidth = alignVoucherFooter ? (fieldWidth + 1) / 2 :
                matchReceipt ? Math.Max(1, fieldWidth - ReceiptEntriesWidth(PetroXDisplay.Current)) : fieldWidth / 2;
            int rightStart = leftWidth + middleGap;
            int rightWidth=Math.Max(1,width-rightStart), y=0;
            int previousRowHeight = RecordFormLayout.VoucherPixels(27);
            var columns=lines.SelectMany(line=>line).Where(s=>s.Included && !commands.Contains(s) &&
                s!=handler && s!=memo && s!=period && s!=userFilter).ToList();
            // In the receipt family the document number, date and branch form the left column.
            var number = documentNumber != null && columns.Contains(documentNumber) ? documentNumber : null;
            var amount = voucherAmount != null && columns.Contains(voucherAmount) ? voucherAmount : null;
            if(number!=null && amount!=null)
            {
                var left=columns.Where(s=>s==number || s.Item.Control is PetroXLabeledField f &&
                    (f.InputControl is DateTimePicker || Caption(f)=="الفرع")).OrderBy(s=>s==number?0:
                    ((PetroXLabeledField)s.Item.Control).InputControl is DateTimePicker?1:2).ToList();
                var right=columns.Except(left).ToList();
                var currency=right.FirstOrDefault(s=>s.Item.Control is PetroXLabeledField f && Caption(f)=="العملة");
                if(currency!=null)right.Remove(currency);
                int currencyWidth = matchReceipt && currency != null ? RecordFormLayout.VoucherPixels(VoucherLayout.MoneyEditorWidth +
                    RecordDisplay.CaptionWidth(PetroXDisplay.Current.Label,currency.Item.Control.Text)) + currency.Insets.Horizontal : rightWidth * 36 / 100;
                while(right.Count>left.Count+1)
                {
                    var metadata=right.LastOrDefault(s=>Caption(s.Item.Control).Contains("الشيك") || Caption(s.Item.Control).Contains("الزبون")) ?? right.Last();
                    right.Remove(metadata);left.Add(metadata);
                }
                if(apply)
                {
                    AlignVoucherCaptions(right.Concat(new[]{memo}));
                    AlignVoucherCaptions(left.Concat(new[]{handler}));
                }
                for(int i=0;i<Math.Max(left.Count,right.Count);i++)
                {
                    var l=i<left.Count?left[i]:null;var r=i<right.Count?right[i]:null;
                    int h=Math.Max(l==null?0:RowHeight(l,leftWidth), r==null?0:RowHeight(r,rightWidth));
                    if(r==amount && currency!=null)h=Math.Max(h,RowHeight(currency,currencyWidth));
                    if(apply)
                    {
                        l?.SetBounds(0,y,leftWidth,h);
                        int reserve=0;
                        if(r==amount && currency!=null)
                        {
                            currency.SetBounds(rightStart,y,currencyWidth,h);reserve=currencyWidth+gap;
                        }
                        r?.SetBounds(rightStart+reserve,y,rightWidth-reserve,h);
                    }
                    y+=h+rowGap;
                }
            }
            else
            {
                foreach(var line in lines)
                {
                    var row=line.Where(columns.Contains).ToList();
                    if(row.Count==0)continue;
                    int colGap=gap,space=Math.Max(row.Count,width-(row.Count-1)*colGap);
                    int h=row.Max(s=>RowHeight(s,Math.Max(1,space/row.Count)));
                    previousRowHeight = h;
                    int x=width;
                    for(int i=0;i<row.Count;i++)
                    {
                        int w=space*(i+1)/row.Count-space*i/row.Count;x-=w;
                        if(apply)row[i].SetBounds(x,y,w,h);
                        x-=colGap;
                    }
                    y+=h+rowGap;
                }
            }

            int start=y;
            if(handler!=null && handler.Included)
            {
                int h=RowHeight(handler,leftWidth);
                if(apply)handler.SetBounds(0,y,leftWidth,h);
                y+=h+rowGap;
            }
            else if ((matchReceipt || alignVoucherFooter) && memo != null && memo.Included)
            {
                int h = alignVoucherFooter ? previousRowHeight : columns.Where(s => s.Item.Control is PetroXLabeledField)
                    .Select(s => RowHeight(s, leftWidth)).DefaultIfEmpty(RecordFormLayout.VoucherPixels(27)).Max();
                y += h + rowGap;
            }
            bool hasFilter=period.Included, hasUser=userFilter!=null && userFilter.Included;
            if(hasFilter || hasUser)
            {
                int natural=hasFilter?WidthOf(period)+period.Insets.Horizontal:0;
                int userWidth = !hasUser ? 0 : matchReceipt ? ReceiptUserFilterWidth() : WidthOf(userFilter);
                int userGap = matchReceipt ? RecordFormLayout.VoucherPixels(8) : gap;
                int pw=Math.Min(leftWidth,natural), uw=Math.Min(leftWidth,userWidth);
                int ph=hasFilter?RowHeight(period,pw):0, uh=hasUser?RowHeight(userFilter,uw):0;
                bool stacked=hasFilter && hasUser && pw+uw+userGap>leftWidth;
                int h=Math.Max(ph,uh);
                if(apply){
                    if(hasFilter)period.SetBounds(leftWidth-pw,y,pw,stacked?ph:h);
                    if(hasUser)userFilter.SetBounds(stacked?leftWidth-uw:leftWidth-pw-(hasFilter?userGap:0)-uw,stacked?y+ph+rowGap:y,uw,stacked?uh:h);
                }
                y+=stacked?ph+rowGap+uh+rowGap:h+rowGap;
            }
            if(memo!=null && memo.Included)
            {
                int height=Math.Max(y-start-rowGap, RowHeight(memo,rightWidth));
                if(apply)memo.SetBounds(rightStart,start,rightWidth,height);
                y=start+height+rowGap;
            }
            return ArrangeCommands(matchReceipt ? Math.Max(0,y-rowGap) : y,width,apply);
        }

        private void AlignVoucherCaptions(IEnumerable<Slot> slots)
        {
            var fields=slots.Where(s=>s!=null && s.Included).Select(s=>s.Item.Control).OfType<PetroXLabeledField>()
                .Where(f=>Caption(f)!="العملة").ToArray();
            int size = fields.Select(f => page.UsesStandardVoucherLayout ?
                RecordFormLayout.VoucherPixels(RecordDisplay.CaptionWidth(PetroXDisplay.Current.Label, f.Caption)) : f.PreferredLabelWidth).DefaultIfEmpty().Max();
            foreach(var field in fields)field.LabelWidth=size;
        }
    }
}
