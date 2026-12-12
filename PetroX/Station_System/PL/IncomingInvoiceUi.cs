using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL
{
    internal static class IncomingInvoiceUi
    {
        internal static decimal ReadQuantity(string text, bool allowSigned = false)
        {
            decimal quantity;
            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out quantity)
                || (!allowSigned && quantity <= 0m) || decimal.Round(quantity, 9) != quantity)
                throw new ArgumentException("أدخل كمية صحيحة موجبة، بتسع خانات عشرية كحد أقصى.");
            return quantity;
        }

        internal static IReadOnlyList<SalesReturnMaterialQuantity> ReadGridMaterials(DataGridView grid)
        {
            if (!grid.EndEdit()) throw new ArgumentException("أكمل تعديل كمية المادة قبل حفظ الفاتورة.");
            if (grid.DataSource != null)
            {
                var manager = grid.BindingContext[grid.DataSource] as CurrencyManager;
                if (manager != null) manager.EndCurrentEdit();
            }
            var quantities = new Dictionary<long, SalesReturnMaterialQuantity>();
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                long materialId;
                if (!long.TryParse(Convert.ToString(row.Cells["materialID"].Value, CultureInfo.InvariantCulture), out materialId)
                    || materialId <= 0) throw new ArgumentException("حدد مادة صحيحة في كل صف من الفاتورة.");
                decimal quantity = ReadQuantity(Convert.ToString(row.Cells["الكمية"].Value, CultureInfo.CurrentCulture));
                SalesReturnMaterialQuantity item;
                if (!quantities.TryGetValue(materialId, out item))
                {
                    item = new SalesReturnMaterialQuantity { MaterialId = materialId,
                        MaterialName = Convert.ToString(row.Cells["المادة"].Value, CultureInfo.CurrentCulture) };
                    quantities.Add(materialId, item);
                }
                item.Quantity += quantity;
            }
            if (quantities.Count == 0) throw new ArgumentException("أدخل مادة وكمية في الفاتورة قبل الحفظ.");
            return quantities.Values.ToList().AsReadOnly();
        }

        internal static long Save(Form owner, string sql, IReadOnlyList<SalesReturnMaterialQuantity> materials,
            DateTime date, string notes, string documentType, long existingEntryId = 0, string proposedDebits = null)
            => SaveBound(owner, sql, materials, date, notes, documentType, existingEntryId, proposedDebits, null);

        internal static long SaveBound(Form owner, string sql, IReadOnlyList<SalesReturnMaterialQuantity> materials,
            DateTime date, string notes, string documentType, long existingEntryId, string proposedDebits, SqlParameter[] parameters)
        {
            IReadOnlyList<SalesReturnTankAllocation> allocations = Array.Empty<SalesReturnTankAllocation>();
            if (materials.Count > 0)
            {
                var tanks = IncomingTankPosting.GetTanks(existingEntryId);
                var previous = existingEntryId > 0 ? IncomingTankPosting.GetAllocations(existingEntryId) : null;
                using (var distribution = new frmSalesReturnTankDistribution(materials, tanks, previous, documentType))
                {
                    if (distribution.ShowDialog(owner) != DialogResult.OK) return 0;
                    allocations = distribution.Allocations;
                }
            }
            return TankCapacityCheck.Save(owner, approval => IncomingTankPosting.SaveBound(sql, materials, allocations, date,
                long.Parse(clsSettings.userID, CultureInfo.InvariantCulture), notes, documentType, existingEntryId, proposedDebits, approval, parameters));
        }

        internal static bool Delete(string sql, long entryId, string documentType)
        {
            try { IncomingTankPosting.Delete(sql, entryId, documentType); return true; }
            catch (Exception ex) { msg.errorMsg("تعذر إلغاء الفاتورة وتوزيع الخزانات.\n" + ex.Message); return false; }
        }

        internal static void ShowSaved(Form owner, long entryId, string documentType)
        {
            if (entryId <= 0) { msg.infMsg("اختر فاتورة محفوظة لاستعراض توزيع الخزانات."); return; }
            try
            {
                var allocations = IncomingTankPosting.GetAllocations(entryId);
                if (allocations.Count == 0)
                {
                    msg.infMsg("لا يوجد توزيع خزانات محفوظ لهذه الفاتورة.");
                    return;
                }
                var materials = IncomingTankPosting.GetInvoiceMaterials(entryId);
                using (var distribution = new frmSalesReturnTankDistribution(materials,
                    IncomingTankPosting.GetTanks(entryId), allocations, documentType, true))
                    distribution.ShowDialog(owner);
            }
            catch (Exception ex) { msg.errorMsg("تعذر استعراض توزيع الخزانات.\n" + ex.Message); }
        }
    }
}
