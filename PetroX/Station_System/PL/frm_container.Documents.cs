using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using dataAcess;
using dataAcess.forms;
using dataAcess.Presentation;

namespace Station_System.PL
{
    public partial class frm_container
    {
        private ToolStripMenuItem StatementDocumentMenu(string type, out Type formType)
        {
            switch (type)
            {
                case "قبض عملاء": formType = typeof(frmRecivingFound); return سندقبضعملاءToolStripMenuItem;
                case "سند قبض متعدد": formType = typeof(frmMultiReceipt); return multiReceiptToolStripMenuItem;
                case "سند صرف متعدد": formType = typeof(frmMultiSpending); return multiSpendingToolStripMenuItem;
                case "صرف عملاء": formType = typeof(frmSpending); return سندصرفعملاءToolStripMenuItem;
                case "سند صرف بين الفروع": formType = typeof(frmBranchSpending); return branchSpendingToolStripMenuItem;
                case "سند قبض بين الفروع": formType = typeof(frmBranchReceiving); return branchReceivingToolStripMenuItem;
                case "سند قيد بين الفروع": formType = typeof(frmBranchJournal); return branchJournalToolStripMenuItem;
                case "قيد بسيط": formType = typeof(frmSimpleTies); return القيودالبسيطةToolStripMenuItem;
                case "قيد مزدوج": formType = typeof(frmMixTies); return القيودالمزدوجةToolStripMenuItem;
                case "رصيد افتتاحي": formType = typeof(frmFirstAmounts); return رصيدافتتاحيToolStripMenuItem;
                case "شراء عملة":
                case "شراء العملات": formType = typeof(frmBuyCurrencies); return شراءالعملاتToolStripMenuItem;
                case "بيع عملة":
                case "بيع العملات": formType = typeof(frmSellCurrencies); return بيعالعملاتToolStripMenuItem;
                case "عمليات البيع اليومية": formType = typeof(frmDailySalse3); return شاشةالمبيعات3ToolStripMenuItem;
                case "فاتورة مرتجع مبيعات": formType = typeof(frmReturnsMaterials); return فاتورةمرتجعمبيعاتToolStripMenuItem;
                case "فاتورة مشتريات مشتقات": formType = typeof(frmSpecialBuies); return فاتورةشراءمشتقاتنفطيةToolStripMenuItem;
                case "فاتورة مشتريات": formType = typeof(frmBuies); return فاتورةالمشترياتوالتوريدToolStripMenuItem;
                case "فاتورة توريد مشتقات": formType = typeof(frmImportMaterials); return فاتورةتوريدمشتقاتنفطيةToolStripMenuItem;
                case "تسوية المخزون": formType = typeof(frmSettlement); return شاشةتسويةالمخزونToolStripMenuItem;
                case "فارق تغيير اسعار البيع": formType = typeof(frmChangePrices); return اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem;
                case "رصيد افتتاحي مشتقات نفطية": formType = typeof(frmFirstAmountMaterials); return رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem;
                case "جرد الصندوق":
                case "جرد الصناديق": formType = typeof(frm_Document_inventory); return جردالصناديقToolStripMenuItem;
                default: formType = null; return null;
            }
        }

        public bool NavigateToStatementDocument(StatementDocument document)
        {
            if (document == null) return false;
            var menu = StatementDocumentMenu(document.Type, out Type formType);
            if (menu == null) return false;
            // A denied request has already shown its specific message. The caller only
            // needs to report unhandled documents, including those without a route.
            if (!BranchPermissions.CheckOpen(formType.Name)) return true;
            for (ToolStripItem item = menu; item != null; item = item.OwnerItem)
                if (!item.Enabled || !item.Available) return false;
            if (document.EntryId <= 0 || !document.Date.HasValue)
            {
                using (var connection = (SqlConnection)((ICloneable)dataAccessLayer.con).Clone())
                using (var command = BranchDatabase.ReadCommand("SELECT ID,DocID,DocType,TheDate FROM tblEntries WHERE " +
                    (document.EntryId > 0 ? "ID=@entry" : "DocType=@type AND DocID=@number"), connection))
                {
                    command.Parameters.Add("@entry", SqlDbType.BigInt).Value = document.EntryId;
                    command.Parameters.Add("@type", SqlDbType.NVarChar, 50).Value = document.Type;
                    command.Parameters.Add("@number", SqlDbType.BigInt).Value = document.Number;
                    BranchDatabase.Open(connection);
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return false;
                        document = new StatementDocument(Convert.ToInt64(reader[0]), Convert.ToInt64(reader[1]), Convert.ToString(reader[2]), BusinessDate.Read(reader[3]));
                        if (reader.Read()) return false;
                    }
                }
            }
            var target = customTabControl1.SelectFormTab(formType) as dataAcess.BaseForm;
            if (target == null)
            {
                openForm(menu, formType);
                target = customTabControl1.SelectFormTab(formType) as dataAcess.BaseForm;
            }
            if (target == null) return false;
            bool opened = target.OpenStatementDocument(document);
            if (opened) target.Activate();
            return opened;
        }
    }
}
