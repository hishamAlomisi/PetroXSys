using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using dataAcess.Presentation;

internal static partial class MenuLayoutRegression
{
    private static void RemovePeriodBusinessEvents(ComboBox selector, Type owner)
    {
        var events = (EventHandlerList)typeof(Component).GetProperty("Events", flags).GetValue(selector, null);
        FieldInfo head = typeof(EventHandlerList).GetFields(flags).Single(field => field.Name == "head" || field.Name == "_head");
        for (object entry = head.GetValue(events); entry != null;)
        {
            FieldInfo[] fields = entry.GetType().GetFields(flags);
            object key = fields.Single(field => field.Name == "key" || field.Name == "_key").GetValue(entry);
            var handler = (Delegate)fields.Single(field => field.Name == "handler" || field.Name == "_handler").GetValue(entry);
            if (handler != null)
                foreach (Delegate callback in handler.GetInvocationList())
                    if (callback.Method.DeclaringType == owner || callback.Method.DeclaringType.DeclaringType == owner)
                        events.RemoveHandler(key, callback);
            entry = fields.Single(field => field.Name == "next" || field.Name == "_next").GetValue(entry);
        }
    }

    private static DateTimePicker[] NativePeriodDates(ComboBox selector)
    {
        PropertyInfo inputs = selector.Parent.GetType().GetProperty("Inputs", flags);
        if (inputs != null) return ((IEnumerable)inputs.GetValue(selector.Parent, null)).Cast<Control>().OfType<DateTimePicker>().ToArray();
        return (DateTimePicker[])Call("PetroXPeriodFields", "ReportDates", selector);
    }

    private static void DateFilterCases()
    {
        foreach (string caption in new[] { "خلال الفترة من", "خلال فترة", "خلال فترة من إلى", "خلال الفترة من الى" })
            Check(DateFilterMode.IsRange(null, caption), "range caption: " + caption);
        foreach (string caption in new[] { "حتى يوم", "خلال يوم", "خلال شهر", "خلال سنة", "كافة السجلات", "خلال الفترة الحالية", "خلال فترة سابقة", "" })
            Check(!DateFilterMode.IsRange(null, caption), "non-range caption: " + caption);
        Check(DateFilterMode.IsRange("between", "اسم مترجم"), "range detection retains the bound query value");
        string[] names = { "frmAjoorReprt", "frmAmanatReport", "frmBuyReports", "frmGeneralReport", "frmReports", "frmStoreReport",
            "frm_AccountingReport", "frm_BranchesAccountingReport", "frm_CurrenciesExchDeffReport", "frm_Daily", "frm_History",
            "frm_ProfessorNoteBook", "frm_FoundAmounts", "frm_SellsAndBuyReports", "frm_SellsAndBuyCashReports", "frm_TrialBalance",
            "frm_arbahLock", "dataAcess.forms.frm_TrialBalance", "frm_TankQuantityReport" };
        int pairs = 0;
        foreach (string name in names)
        using (Form form = Construct(name))
        {
            var selectors = All(form).OfType<ComboBox>().Where(selector => (bool)Call("PetroXPeriodFields", "IsPeriodSelectorName", selector.Name)).ToArray();
            int formPairs = 0;
            foreach (ComboBox selector in selectors)
            {
                DateTimePicker[] dates = NativePeriodDates(selector);
                if (dates.Length < 2) continue;
                formPairs++;
                pairs++;
                RemovePeriodBusinessEvents(selector, form.GetType());
                var modes = new DataTable();
                modes.Columns.Add("value"); modes.Columns.Add("caption");
                modes.Rows.Add("month", "خلال شهر");
                modes.Rows.Add("between", "خلال الفترة من");
                modes.Rows.Add("day", "حتى يوم");
                modes.Rows.Add("single", "خلال يوم");
                modes.Rows.Add("custom", "خلال فترة من إلى");
                modes.Rows.Add("year", "خلال سنة");
                selector.DataSource = null;
                selector.Items.Clear();
                selector.DisplayMember = "caption";
                selector.ValueMember = "value";
                selector.DataSource = modes;
                selector.BindingContext = new BindingContext();
                IntPtr handle = selector.Handle;
                selector.SelectedIndex = 0;
                var originalDates = dates.ToArray();
                int selectionEvents = 0;
                selector.SelectedIndexChanged += delegate { selectionEvents++; };
                Call("PetroXPeriodFields", "Apply", form);
                foreach (DateTimePicker date in dates) { IntPtr dateHandle = date.Handle; }
                DateTime[] values = dates.Select(date => date.Value).ToArray();
                foreach (int mode in new[] { 0, 1, 2, 1, 3, 4, 5, 0 })
                {
                    selector.SelectedIndex = mode;
                    bool range = mode == 1 || mode == 4;
                    string context = name + "/" + selector.Name + "/" + mode;
                    Check((bool)Call("RecordFormLayout", "LocalVisible", dates[0]), context + " retains the first date");
                    Check(dates.Skip(1).All(date => (bool)Call("RecordFormLayout", "LocalVisible", date) == range), context + " second date visibility follows range selection");
                    Check(dates.Select(date => date.Value).SequenceEqual(values), context + " preserves date values");
                }
                Check(selectionEvents > 0 && NativePeriodDates(selector).SequenceEqual(originalDates), name + " retains source editors and selection events");
            }
            Check(formPairs > 0, name + " has date-range visibility coverage");
        }
        Check(pairs >= 20, "date visibility covers the native report filters, including both tabs");
        Console.WriteLine("Native date filter pairs=" + pairs);
        TrialBalanceSelectorCases();
        MonthlyBalancesYearCases();
    }

    private static void MonthlyBalancesYearCases()
    {
        using (Form form = Construct("frm_MonthAmounts"))
        using (var host = new Form { ClientSize = new System.Drawing.Size(1280, 720), ShowInTaskbar = false, Opacity = 0 })
        {
            RemoveBusinessEvents(form);
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            form.GetType().GetMethod("ConfigureYearPicker", flags).Invoke(form, null);
            var date = (DateTimePicker)Named(form, "dtp_selected");
            date.Value = new DateTime(2026, 12, 6);
            DateTime original = date.Value;
            foreach (int fontSize in new[] { 9, 14, 9 })
            {
                Apply(form, fontSize);
                ShowGeometryOnly(form, host);
                Call("PetroXDisplay", "ApplyDateFormat", date);
                Check(date.Format == DateTimePickerFormat.Custom && date.CustomFormat == "yyyy" &&
                    date.Text.Length == 4 && date.Text.All(char.IsDigit),
                    "monthly balances shows only the year after display settings at " + fontSize +
                    ": " + date.Format + "/" + date.CustomFormat + "/" + date.Text);
                Check(date.ShowUpDown && date.Value == original,
                    "monthly balances retains the year spinner and selected value at " + fontSize);
            }
            using (var fullDate = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy/M/dd" })
            {
                Call("PetroXDisplay", "ApplyDateFormat", fullDate);
                Check(fullDate.CustomFormat == "dd/MM/yyyy", "ordinary date editors retain full-date formatting");
            }
        }
    }

    private static void TrialBalanceSelectorCases()
    {
        using (var form = new dataAcess.forms.frm_TrialBalance())
        using (var host = new Form { ClientSize = new System.Drawing.Size(1280, 720), ShowInTaskbar = false, Opacity = 0 })
        {
            RemoveBusinessEvents(form);
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            var selectors = new[] { "cmbBranch1", "cmbShowType1", "cmbLevel" }.Select(name => (ComboBox)Named(form, name)).ToArray();
            var data = selectors.Select(selector => selector.DataSource).ToArray();
            Apply(form, 9);
            ShowGeometryOnly(form, host);
            Check(selectors.All(selector => selector.Visible && selector.Parent.GetType().Name == "PetroXComboField") &&
                selectors.Select(selector => selector.DataSource).SequenceEqual(data), "trial balance retains all original selectors and bindings in shared fields");
            var date = (DateTimePicker)Named(form, "dtp_1");
            var end = (DateTimePicker)Named(form, "dtpTo_1");
            selectors[1].SelectedIndex = 2;
            Check(end.Visible, "trial balance retains the end date in range mode");
            selectors[1].SelectedIndex = 3;
            Check(!end.Visible && date.CustomFormat == "MM-yyyy", "trial balance retains month display");
            selectors[1].SelectedIndex = 4;
            Check(date.CustomFormat == "yyyy", "trial balance retains year display");
            selectors[1].SelectedIndex = 0;
            Check(!end.Visible && date.CustomFormat == "dd/MM/yyyy", "trial balance restores date display");
        }
    }
}
