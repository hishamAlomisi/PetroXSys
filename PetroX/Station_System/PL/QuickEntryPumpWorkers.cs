using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace Station_System.PL
{
    internal static class QuickEntryPumpWorkers
    {
        internal static long ReadId(object value)
        {
            long id;
            return value != null && value != DBNull.Value
                && long.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out id) && id > 0 ? id : 0;
        }

        internal static bool IsLinked(DataTable assignments, long pumpId, long workerId)
        {
            return assignments != null && assignments.Rows.Cast<DataRow>().Any(row =>
                ReadId(row["pumpID"]) == pumpId && ReadId(row["id"]) == workerId);
        }

        internal static DataTable CreateOptions(DataTable assignments, DataTable allWorkers,
            long pumpId, long selectedWorkerId, bool preserveSavedWorker)
        {
            var result = new DataTable();
            result.Columns.Add("id", typeof(long));
            result.Columns.Add("workerName", typeof(string));
            var included = new HashSet<long>();
            if (assignments != null)
            {
                foreach (DataRow row in assignments.Rows.Cast<DataRow>()
                    .Where(row => ReadId(row["pumpID"]) == pumpId).OrderBy(row => ReadId(row["id"])))
                {
                    long id = ReadId(row["id"]);
                    if (id > 0 && included.Add(id)) result.Rows.Add(id, Convert.ToString(row["workerName"]));
                }
            }
            // An existing invoice must keep its recorded worker if the pump assignments later change.
            if (preserveSavedWorker && selectedWorkerId > 0 && included.Add(selectedWorkerId))
            {
                DataRow worker = allWorkers == null ? null : allWorkers.Rows.Cast<DataRow>()
                    .FirstOrDefault(row => ReadId(row["id"]) == selectedWorkerId);
                result.Rows.Add(selectedWorkerId, worker == null
                    ? "عامل رقم " + selectedWorkerId.ToString(CultureInfo.InvariantCulture)
                    : Convert.ToString(worker["workerName"]));
            }
            return result;
        }

        internal static DataTable FilterRows(DataTable rows, string invoiceNumber, long workerId,
            long materialId, bool newInvoice, DataTable assignments)
        {
            DataTable result = rows.Clone();
            foreach (DataRow row in rows.Rows)
            {
                if (row.RowState == DataRowState.Deleted
                    || Convert.ToString(row["st_EntryID"], CultureInfo.InvariantCulture) != invoiceNumber) continue;
                long pumpId = ReadId(row["pumpID"]);
                long rowMaterialId = ReadId(row["materialID"]);
                if (materialId > 0 && rowMaterialId > 0 && rowMaterialId != materialId) continue;
                if (pumpId > 0 && workerId > 0
                    && (newInvoice ? !IsLinked(assignments, pumpId, workerId) : ReadId(row["workerID"]) != workerId)) continue;
                result.ImportRow(row);
                if (pumpId == 0) dataAcess.Presentation.GridSummaryRows.Mark(result.Rows[result.Rows.Count - 1]);
                if (pumpId > 0 && newInvoice && workerId > 0)
                {
                    result.Rows[result.Rows.Count - 1]["اسم العامل"] = workerId;
                    result.Rows[result.Rows.Count - 1]["workerID"] = workerId;
                }
            }
            return result;
        }

        internal static List<DataRow> InvoiceRows(DataTable visible, DataTable saved, string invoiceNumber)
        {
            var edits = (visible?.AsEnumerable() ?? Enumerable.Empty<DataRow>())
                .Where(row => row.RowState != DataRowState.Deleted && ReadId(row["pumpID"]) > 0).ToList();
            if (saved == null) return edits;
            // رقم is the row number within this invoice, including separate sales by the same pump.
            var byPosition = edits.ToDictionary(row => ReadId(row["رقم"]));
            var result = new List<DataRow>();
            foreach (var row in saved.AsEnumerable().Where(row => row.RowState != DataRowState.Deleted &&
                Convert.ToString(row["st_EntryID"], CultureInfo.InvariantCulture) == invoiceNumber && ReadId(row["pumpID"]) > 0))
            {
                long position = ReadId(row["رقم"]);
                if (byPosition.TryGetValue(position, out var edited))
                {
                    result.Add(edited);
                    byPosition.Remove(position);
                }
                else result.Add(row);
            }
            result.AddRange(edits.Where(row => byPosition.ContainsKey(ReadId(row["رقم"]))));
            return result;
        }

        private static readonly string[] SaleFields =
        {
            "pumpID", "materialID", "storageID", "workerID", "القراءة السابقة", "القراءة الحالية",
            "فارق القراءة", "سعر اللتر", "القيمة", "amanat", "lastPrice"
        };

        internal static bool PumpRowsChanged(DataTable visible, DataTable saved, string invoiceNumber)
        {
            // FilterRows copies the displayed lines. Only compare those copies, before HasSale
            // drops cleared readings. Two sales by one pump have distinct invoice positions.
            var originals = saved.AsEnumerable().Where(row => row.RowState != DataRowState.Deleted &&
                Convert.ToString(row["st_EntryID"], CultureInfo.InvariantCulture) == invoiceNumber && ReadId(row["pumpID"]) > 0)
                .ToDictionary(row => ReadId(row["رقم"]));
            foreach (DataRow row in visible.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    if (ReadId(row["pumpID", DataRowVersion.Original]) > 0) return true;
                    continue;
                }
                if (ReadId(row["pumpID"]) == 0) continue;
                if (!originals.TryGetValue(ReadId(row["رقم"]), out var original) ||
                    SaleFields.Any(field => Number(row[field]) != Number(original[field]))) return true;
            }
            return false;
        }

        internal static decimal Number(object value)
        {
            if (value == null || value == DBNull.Value) return 0m;
            if (!(value is string text)) return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(text)) return 0m;
            return decimal.Parse(dataAcess.Presentation.NumberBox.Normalize(text), NumberStyles.Number | NumberStyles.AllowExponent,
                CultureInfo.InvariantCulture);
        }

        internal static bool HasSale(DataRow row) => !string.IsNullOrWhiteSpace(Convert.ToString(row["القراءة الحالية"])) &&
            Number(row["فارق القراءة"]) != 0m;
    }
}
