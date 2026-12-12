using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    // These are presentation rows. Keep the flag outside the DataTable schema used for posting and printing.
    public static class GridSummaryRows
    {
        private static readonly ConditionalWeakTable<DataRow, object> marked = new ConditionalWeakTable<DataRow, object>();
        public static DataRow Mark(DataRow row)
        {
            marked.GetOrCreateValue(row);
            return row;
        }
        public static bool Contains(DataRow row) => row != null && marked.TryGetValue(row, out _);

        private static readonly Color subtotalFill = Color.FromArgb(234, 241, 248);
        private static readonly Color totalFill = Color.FromArgb(216, 229, 209);
        private static readonly Color unbalancedFill = Color.FromArgb(252, 232, 230);
        private static readonly Color selectedFill = Color.FromArgb(55, 93, 140);

        public static void ApplyFinancialStyle(DataGridViewCellStyle style, bool subtotal = false, bool balanced = true)
        {
            style.BackColor = subtotal ? subtotalFill : balanced ? totalFill : unbalancedFill;
            style.ForeColor = Color.Black;
            style.SelectionBackColor = selectedFill;
            style.SelectionForeColor = Color.White;
        }

        public static bool HasFinancialStyle(DataGridViewCellStyle style) => style.SelectionBackColor == selectedFill &&
            (style.BackColor == subtotalFill || style.BackColor == totalFill || style.BackColor == unbalancedFill);

        // SQL UNION reports mark the extra totals in the projection, before binding or printing by ordinal.
        public static DataTable Extract(DataTable table)
        {
            const string marker = "__PetroXSummary";
            if (table != null && table.Columns.Contains(marker))
            {
                foreach (DataRow row in table.Rows)
                    if (row[marker] != System.DBNull.Value && System.Convert.ToBoolean(row[marker])) Mark(row);
                table.Columns.Remove(marker);
            }
            return table;
        }

        public static void MergeSummaries(DataTable destination, DataTable summaries)
        {
            int count = destination.Rows.Count;
            destination.Merge(summaries);
            for (int i = count; i < destination.Rows.Count; i++) Mark(destination.Rows[i]);
        }

        public static void CopyFlag(DataRow source, DataRow destination)
        {
            if (Contains(source)) Mark(destination);
        }

        public static void NormalizeJournalBalances(DataTable table)
        {
            if (table == null || !table.Columns.Contains("parentId") || !table.Columns.Contains("mcAmount") ||
                !table.Columns.Contains("الحساب") || !table.Columns.Contains("المقابل مدين") || !table.Columns.Contains("المقابل دائن")) return;

            DataRow[] rows = table.Rows.Cast<DataRow>().ToArray();
            foreach (DataRow summary in rows.Where(row => IsJournalSummary(Convert.ToString(row["الحساب"]))))
            {
                object parentId = summary["parentId"];
                DataRow[] details = rows.Where(row => Equals(row["parentId"], parentId) &&
                    !IsJournalSummary(Convert.ToString(row["الحساب"]))).ToArray();
                decimal debit = 0m;
                decimal credit = 0m;
                decimal balance = 0m;
                bool valid = true;
                foreach (DataRow detail in details)
                {
                    if (!MoneyText.TryParse(Convert.ToString(detail["mcAmount"], CultureInfo.InvariantCulture), out decimal amount))
                    {
                        valid = false;
                        break;
                    }
                    balance += amount;
                    if (amount < 0m) debit -= amount;
                    else credit += amount;
                }
                if (!valid) continue;

                string kind = Convert.ToString(summary["الحساب"]);
                if (kind.Contains("الاجمالي"))
                {
                    summary["المقابل مدين"] = MoneyText.Sql(debit);
                    summary["المقابل دائن"] = MoneyText.Sql(credit);
                }
                else
                {
                    summary["المقابل مدين"] = balance < 0m ? MoneyText.Sql(-balance) : string.Empty;
                    summary["المقابل دائن"] = balance > 0m ? MoneyText.Sql(balance) : string.Empty;
                }
                summary["mcAmount"] = MoneyText.Sql(balance);
            }
        }

        private static bool IsJournalSummary(string account)
        {
            return account != null && (account.Contains("الاجمالي") || account.Contains("الرصيد"));
        }
    }
}
