using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace dataAcess
{
    public static class EntryDocumentTypes
    {
        public const string AllDocuments = "AllDocs";
        public const string AllDocumentsLabel = "<<كافة المستندات>>";

        public static IReadOnlyList<string> Names { get; } = Array.AsReadOnly(new[]
        {
            "قبض عملاء", "صرف عملاء", "سند قبض متعدد", "سند صرف متعدد",
            "سند صرف بين الفروع", "سند قبض بين الفروع", "سند قيد بين الفروع", "قيد بعيد",
            "قيد بسيط", "قيد مزدوج", "رصيد افتتاحي", "جرد الصندوق",
            "شراء عملة", "بيع عملة", "شراء العملات", "بيع العملات",
            "عمليات البيع اليومية", "فاتورة مرتجع مبيعات", "فاتورة مشتريات",
            "فاتورة مشتريات مشتقات", "فاتورة توريد مشتقات", "تسوية المخزون",
            "فارق تغيير اسعار البيع", "رصيد افتتاحي مشتقات نفطية",
            "صرف كمية بين الفروع", "توريد كمية بين الفروع"
        });

        public static DataTable Choices(string valueColumn, string textColumn, string allValue = AllDocuments,
            IEnumerable<string> additionalNames = null)
        {
            var table = new DataTable();
            table.Columns.Add(valueColumn);
            table.Columns.Add(textColumn);
            table.Rows.Add(allValue, AllDocumentsLabel);
            foreach (string name in Names.Concat(additionalNames ?? Enumerable.Empty<string>())
                .Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()).Distinct(StringComparer.Ordinal))
                table.Rows.Add(name, name);
            return table;
        }
    }
}
