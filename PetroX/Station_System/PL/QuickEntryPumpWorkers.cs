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
    }
}
