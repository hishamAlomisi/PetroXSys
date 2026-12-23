using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace dataAcess
{
    // The operation and its audit record use the same transaction. Never read the edited UI row as the old value.
    public sealed partial class OperationHistory
    {
        private readonly SqlTransaction tx;
        private readonly long key;
        private readonly string document, query;
        private readonly Snapshot before;
        private readonly long user;
        private readonly SqlParameter[] parameters;
        private bool skipUnchanged;

        private OperationHistory(SqlTransaction transaction, string docType, long id, string sql, params SqlParameter[] args)
        {
            tx = transaction;
            key = id;
            document = docType;
            query = sql;
            parameters = args;
            user = Convert.ToInt64(clsSettings.userID, CultureInfo.InvariantCulture);
            before = Read() ?? throw new InvalidOperationException("تغيّر السجل أو لم يعد متاحاً في الفرع الحالي. حدّث البيانات ثم أعد المحاولة.");
        }

        public static OperationHistory Capture(SqlTransaction tx, string docType, long id, string query) =>
            new OperationHistory(tx, docType, id, query);

        // Setup screens can be used before sign-in (including the database installer).
        // Capture the entire logical setting, even when its children are replaced by DELETE + INSERT.
        public static OperationHistory CaptureSettings(SqlTransaction tx, string docType, long id, string query, params SqlParameter[] args) =>
            BranchDatabase.IsInstalled && clsSettings.BranchID > 0 && long.TryParse(clsSettings.userID, out long actor) && actor > 0
                ? new OperationHistory(tx, docType, id, query, args) { skipUnchanged = true } : null;

        private sealed class Snapshot
        {
            internal long Number;
            internal readonly List<string> Columns = new List<string>();
            internal readonly Dictionary<string, string> Values = new Dictionary<string, string>();
            internal string[] Align(string[] columns) => columns.Select(c => Values.TryGetValue(c, out var value) ? value : "").ToArray();
        }

        // First result is the document, subsequent results are ordered details. Keep absent fields blank on their side.
        private Snapshot Read()
        {
            using var command = new SqlCommand(query, tx.Connection, tx);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = key;
            foreach (var parameter in parameters) command.Parameters.Add(((ICloneable)parameter).Clone());
            using var reader = command.ExecuteReader();
            var snapshot = new Snapshot { Number = key };
            int set = 0;
            do
            {
                int row = 0;
                while (reader.Read())
                {
                    row++;
                    string prefix = set == 0 && row == 1 ? "" : row.ToString(CultureInfo.InvariantCulture) + " · ";
                    for (int index = 0; index < reader.FieldCount; index++)
                    {
                        string caption = reader.GetName(index);
                        object value = reader.GetValue(index);
                        if (set == 0 && row == 1 && caption == "الرقم" && value != DBNull.Value)
                            snapshot.Number = Convert.ToInt64(value, CultureInfo.InvariantCulture);
                        string column = prefix + caption;
                        if (snapshot.Values.ContainsKey(column)) column += " (" + (set + 1) + ")";
                        snapshot.Columns.Add(column);
                        snapshot.Values.Add(column, Format(value, caption));
                    }
                }
                if (set++ == 0 && row == 0) return null;
            } while (reader.NextResult());
            return snapshot;
        }

        private static string Format(object value, string caption) => value == null || value == DBNull.Value ? "" :
            BusinessDate.CellText(value, caption) ?? Convert.ToString(value, CultureInfo.InvariantCulture);

        public void Complete(string action = null)
        {
            var after = Read();
            if (action == null) action = after == null ? "حذف" : "تعديل";
            if (after == null && action != "حذف" && action != "حذف صف")
                throw new InvalidOperationException("تعذرت قراءة السجل بعد التعديل.");
            if (action == "حذف" || action == "حذف صف")
            {
                if (after != null) throw new InvalidOperationException("لم يتم حذف السجل المحدد.");
                after = null;
            }
            var columns = after == null ? before.Columns.ToArray() : before.Columns.Union(after.Columns).ToArray();
            if (skipUnchanged && after != null && before.Columns.SequenceEqual(after.Columns) && before.Align(columns).SequenceEqual(after.Align(columns))) return;
            Write(tx, before.Number, action, document, columns, before.Align(columns), after?.Align(columns), user);
        }

        // Legacy records use '$'. Only mark an array when escaping is needed, including a literal marker at the start.
        private const string Marker = "~px2~";
        private static string Join(string[] fields)
        {
            if (fields == null || fields.Length == 0) return "";
            if (!(fields[0] ?? "").StartsWith(Marker, StringComparison.Ordinal) && !fields.Any(x => x?.Contains("$") == true))
                return string.Join("$", fields);
            return Marker + string.Join("$", fields.Select(x => (x ?? "").Replace("%", "%25").Replace("$", "%24")));
        }

        public static string[] Split(string text)
        {
            text = text ?? "";
            if (!text.StartsWith(Marker, StringComparison.Ordinal)) return text.Split('$');
            return text.Substring(Marker.Length).Split('$').Select(x => x.Replace("%24", "$").Replace("%25", "%")).ToArray();
        }

        internal static void WriteRows(SqlTransaction tx, long docId, string action, string docType,
            DataRow before, DataRow after, int count, long userId)
        {
            var names = (before ?? after).Table.Columns.Cast<DataColumn>().Take(count).Select(c => c.ColumnName).ToArray();
            string[] Values(DataRow row) => row == null ? null : names.Select(c => Format(row[c], c)).ToArray();
            Write(tx, docId, action, docType, names, Values(before), Values(after), userId);
        }

        public static void Write(SqlTransaction tx, long docId, string action, string docType,
            string[] columns, string[] before, string[] after, long userId)
        {
            if (columns == null || before != null && before.Length != columns.Length || after != null && after.Length != columns.Length)
                throw new ArgumentException("عدد قيم المحفوظات لا يطابق عدد الحقول.");
            Insert(tx.Connection, tx, docId, action, docType, Join(columns), Join(before), Join(after), userId);
        }

        internal static void Insert(SqlConnection connection, SqlTransaction tx, long id, string action, string type,
            string columns, string before, string after, long user)
        {
            var time = DateTime.Now;
            var now = time.AddTicks(-(time.Ticks % TimeSpan.TicksPerSecond));
            using var command = new SqlCommand(Requests.HistorySql, connection, tx);
            command.Parameters.Add("@docId", SqlDbType.BigInt).Value = id;
            command.Parameters.Add("@action", SqlDbType.NVarChar, 50).Value = action ?? "";
            command.Parameters.Add("@docType", SqlDbType.NVarChar, 50).Value = type ?? "";
            command.Parameters.Add("@cols", SqlDbType.NVarChar, -1).Value = columns ?? "";
            command.Parameters.Add("@old", SqlDbType.NVarChar, -1).Value = before ?? "";
            command.Parameters.Add("@new", SqlDbType.NVarChar, -1).Value = after ?? "";
            command.Parameters.Add("@historyDate", SqlDbType.DateTime).Value = now;
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = user;
            command.Parameters.Add("@time", SqlDbType.VarChar, 30).Value = BusinessDate.SqlTimestamp(now);
            command.ExecuteNonQuery();
        }
    }
}
