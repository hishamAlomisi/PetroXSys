using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Station_System.PL
{
    public sealed class BasicSystemAccountField
    {
        public string Column { get; private set; }
        public string Caption { get; private set; }
        public string Prefix { get; private set; }
        public bool IsParent { get; private set; }
        public string DefaultNumber { get; private set; }
        internal BasicSystemAccountField(string column, string caption, string prefix, bool parent, string defaultNumber)
        { Column = column; Caption = caption; Prefix = prefix; IsParent = parent; DefaultNumber = defaultNumber; }
    }

    public sealed class BasicSystemAccount
    {
        public long Id { get; internal set; }
        public string Number { get; internal set; }
        public string Name { get; internal set; }
        public string ParentNumber { get; internal set; }
        public string Type { get; internal set; }
        public int Level { get; internal set; }
        public string Display { get { return Number.Length == 0 ? "— بدون تحديد —" : Number + " — " + Name; } }
        public override string ToString() { return Display; }
    }

    public static class BasicSystemSettingsRepository
    {
        internal const string AccountSearchSetting = "AccountSearchMatchAnywhere";
        internal static Func<SqlConnection> ConnectionFactory;
        internal static IReadOnlyList<BasicSystemAccountField> GeneralAccountFields { get; } = Array.AsReadOnly(new[]
        {
            new BasicSystemAccountField("CashParentAccountNumber", "الحساب الأب لحسابات الصناديق", "121", true, "1211"),
            new BasicSystemAccountField("BankParentAccountNumber", "الحساب الأب لحسابات الصرافين والبنوك", "121", true, "1212"),
            new BasicSystemAccountField("WalletParentAccountNumber", "الحساب الأب لحسابات المحافظ الإلكترونية", "121", true, "1213"),
            new BasicSystemAccountField("SupplierParentAccountNumber", "الحساب الأب لحسابات الموردين", "23", true, "232"),
            new BasicSystemAccountField("CustomerParentAccountNumber", "الحساب الأب لحسابات العملاء", "123", true, "1236"),
            new BasicSystemAccountField("SalesAccountNumber", "حساب المبيعات", "43", false, "431"),
            new BasicSystemAccountField("CostOfSalesAccountNumber", "حساب تكلفة المبيعات", "32", false, "328"),
            new BasicSystemAccountField("SalesReturnsAccountNumber", "حساب مردود المبيعات", "32", false, "326"),
            new BasicSystemAccountField("FuelPriceDifferenceAccountNumber", "حساب فوارق تغيير أسعار المشتقات", "32", false, "329"),
            new BasicSystemAccountField("SalesDiscountAccountNumber", "حساب الخصوم في سعر البيع", "3", false, null),
            new BasicSystemAccountField("SalesUnloadingDifferenceAccountNumber", "حساب فوارق تفريغ كميات البيع", "3", false, null),
            new BasicSystemAccountField("PurchaseUnloadingDifferenceAccountNumber", "حساب فوارق تفريغ كميات الشراء", "3", false, null),
            new BasicSystemAccountField("EvaporationDifferenceAccountNumber", "حساب فوارق كميات التبخّر", "3", false, null),
            new BasicSystemAccountField("SalesTransportIncomeAccountNumber", "حساب أجور نقل البيع", "4", false, null),
            new BasicSystemAccountField("MaterialShortageSurplusIncomeAccountNumber", "حساب إيرادات عجز ووفر المواد", "42", false, "421")
        });

        internal static IReadOnlyList<BasicSystemAccountField> DifferenceAccountFields { get; } = Array.AsReadOnly(new[]
        {
            new BasicSystemAccountField("CustomerPurchaseDifferenceAccountNumber", "حساب فوارق شراء العملاء", "3", false, null),
            new BasicSystemAccountField("CustomerSaleDifferenceAccountNumber", "حساب فوارق بيع العملاء", "3", false, null),
            new BasicSystemAccountField("CurrencyExchangeDifferenceAccountNumber", "حساب فوارق تبديل العملات", "3", false, null),
            new BasicSystemAccountField("PurchaseDifferenceAccountNumber", "حساب فوارق المشتريات", "3", false, null)
        });

        private static readonly BasicSystemAccountField[] fields = GeneralAccountFields.Concat(DifferenceAccountFields).ToArray();

        public static IList<BasicSystemAccountField> Fields { get { return Array.AsReadOnly(fields); } }
        public static readonly string CreateSchemaSql = BuildSchemaSql();

        private static SqlConnection Open()
        {
            SqlConnection connection = ConnectionFactory == null ? TankRepository.OpenConnection() : ConnectionFactory();
            if (connection == null) throw new InvalidOperationException("لم يتم الاتصال بقاعدة البيانات.");
            dataAcess.BranchDatabase.Open(connection);
            return connection;
        }

        private static string BuildSchemaSql()
        {
            var sql = new StringBuilder(@"
SET XACT_ABORT ON;
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.BasicSystemSettings.schema',
    @LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=15000;
IF @lockResult<0 BEGIN RAISERROR(N'تعذر تهيئة الإعدادات الأساسية؛ أعد المحاولة.',16,1); RETURN; END;
IF OBJECT_ID(N'dbo.tblBasicSystemSettings',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblBasicSystemSettings
    (
        id smallint NOT NULL CONSTRAINT PK_tblBasicSystemSettings PRIMARY KEY
            CONSTRAINT CK_tblBasicSystemSettings_SingleRow CHECK(id=1),
");
            foreach (var field in fields) sql.Append("        ").Append(field.Column).Append(" nvarchar(150) NULL,\n");
            sql.Append(@"        UpdatedAt datetime NOT NULL CONSTRAINT DF_tblBasicSystemSettings_UpdatedAt DEFAULT(GETDATE())
    );
END;
");
            foreach (var field in DifferenceAccountFields)
                sql.Append("IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'").Append(field.Column).AppendLine("') IS NULL")
                    .Append("    ALTER TABLE dbo.tblBasicSystemSettings ADD ").Append(field.Column).AppendLine(" nvarchar(150) NULL;");
            sql.Append(@"
IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'DisplayDecimalPlaces') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD DisplayDecimalPlaces tinyint NOT NULL
        CONSTRAINT DF_BasicSettings_DisplayDecimalPlaces DEFAULT (3) WITH VALUES
        CONSTRAINT CK_BasicSettings_DisplayDecimalPlaces CHECK (DisplayDecimalPlaces BETWEEN 0 AND 9);
IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'AccountSearchMatchAnywhere') IS NULL
    ALTER TABLE dbo.tblBasicSystemSettings ADD AccountSearchMatchAnywhere bit NOT NULL
        CONSTRAINT DF_BasicSettings_AccountSearchMatchAnywhere DEFAULT (1) WITH VALUES;
IF NOT EXISTS(SELECT 1 FROM dbo.tblBasicSystemSettings WITH(UPDLOCK,HOLDLOCK) WHERE id=1)
BEGIN
    INSERT INTO dbo.tblBasicSystemSettings(id,");
            sql.Append(string.Join(",", GeneralAccountFields.Select(f => f.Column))).Append(")\n    SELECT 1");
            foreach (var field in GeneralAccountFields)
            {
                if (field.DefaultNumber == null) sql.Append(",NULL");
                else sql.Append(",(SELECT TOP(1) LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber))) FROM dbo.tblAccounts WHERE LTRIM(RTRIM(CONVERT(nvarchar(150),accountNumber)))=N'")
                    .Append(field.DefaultNumber).Append("' ORDER BY id)");
            }
            sql.Append(";\nEND;\n");
            return sql.ToString();
        }

        private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql)
        { var command = dataAcess.BranchDatabase.ReadCommand(sql, connection, transaction);
            command.CommandTimeout = 40;
            return command; }

        private static void EnsureSchema(SqlConnection connection)
        {
            using (var transaction = connection.BeginTransaction())
            {
                try { using (var command = Command(connection, transaction, CreateSchemaSql)) command.ExecuteNonQuery(); transaction.Commit(); }
                catch { transaction.Rollback(); throw; }
            }
        }

        public static void EnsureSchema()
        { using (var connection = Open()) EnsureSchema(connection); }

        public static int LoadDisplayDecimalPlaces()
            => LoadRuntimePreferences().DisplayDecimalPlaces;

        internal static (int DisplayDecimalPlaces, bool AccountSearchMatchAnywhere) LoadRuntimePreferences()
        {
            using (var connection = Open())
            using (var command = Command(connection, null, @"
DECLARE @places tinyint = 3, @search bit = 1;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'DisplayDecimalPlaces') IS NOT NULL
    EXEC sys.sp_executesql N'SELECT @value=DisplayDecimalPlaces FROM dbo.tblBasicSystemSettings WHERE id=1',
        N'@value tinyint OUTPUT', @value=@places OUTPUT;
IF COL_LENGTH(N'dbo.tblBasicSystemSettings', N'AccountSearchMatchAnywhere') IS NOT NULL
    EXEC sys.sp_executesql N'SELECT @value=AccountSearchMatchAnywhere FROM dbo.tblBasicSystemSettings WHERE id=1',
        N'@value bit OUTPUT', @value=@search OUTPUT;
SELECT @places, @search;"))
            using (var reader = command.ExecuteReader())
                return reader.Read() ? (reader.GetByte(0), reader.GetBoolean(1)) : (3, true);
        }

        public static Dictionary<string, string> Load()
        {
            using (var connection = Open())
            {
                EnsureSchema(connection);
                using (var command = Command(connection, null, "SELECT * FROM dbo.tblBasicSystemSettings WHERE id=1"))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("لم يتم العثور على سجل التهيئة الأساسية.");
                    var values = new Dictionary<string, string>(StringComparer.Ordinal);
                    foreach (var field in fields) values[field.Column] = reader[field.Column] == DBNull.Value ? null : Convert.ToString(reader[field.Column], CultureInfo.InvariantCulture).Trim();
                    values["DisplayDecimalPlaces"] = Convert.ToString(reader["DisplayDecimalPlaces"], CultureInfo.InvariantCulture);
                    values[AccountSearchSetting] = Convert.ToString(reader[AccountSearchSetting], CultureInfo.InvariantCulture);
                    return values;
                }
            }
        }

        public static List<BasicSystemAccount> FromDataTable(DataTable table)
        {
            if (table == null) throw new ArgumentNullException("table");
            var accounts = new List<BasicSystemAccount>();
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                accounts.Add(new BasicSystemAccount { Id = Convert.ToInt64(row["id"], CultureInfo.InvariantCulture),
                    Number = Convert.ToString(row["accountNumber"], CultureInfo.InvariantCulture).Trim(),
                    Name = Convert.ToString(row["accountName"], CultureInfo.InvariantCulture).Trim(),
                    ParentNumber = Convert.ToString(row["fatherNumber"], CultureInfo.InvariantCulture).Trim(),
                    Type = Convert.ToString(row["accountType"], CultureInfo.InvariantCulture).Trim() });
            }
            var byNumber = accounts.GroupBy(a => a.Number, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
            foreach (var account in accounts) account.Level = GetLevel(account, byNumber);
            return accounts;
        }

        private static int GetLevel(BasicSystemAccount account, IDictionary<string, BasicSystemAccount> byNumber)
        {
            if (account.Number.Length == 0 || account.Number == "0") return 0;
            int level = 1;
            var visited = new HashSet<string>(StringComparer.Ordinal) { account.Number };
            var current = account;
            while (current.ParentNumber != "0")
            {
                if (current.ParentNumber.Length == 0 || !visited.Add(current.ParentNumber)) return 0;
                BasicSystemAccount parent;
                if (!byNumber.TryGetValue(current.ParentNumber, out parent)) return 0;
                level++;
                current = parent;
            }
            return level;
        }

        private static List<BasicSystemAccount> ReadAccounts(SqlConnection connection, SqlTransaction transaction)
        {
            using (var command = Command(connection, transaction,
                "SELECT id,accountNumber,accountName,fatherNumber,accountType FROM dbo.tblAccounts" + (transaction == null ? "" : " WITH(HOLDLOCK)") + " ORDER BY id"))
            using (var adapter = new SqlDataAdapter(command))
            { var table = new DataTable(); adapter.Fill(table); return FromDataTable(table); }
        }

        public static List<BasicSystemAccount> LoadAccounts()
        { using (var connection = Open()) return ReadAccounts(connection, null); }

        public static bool IsAllowed(BasicSystemAccount account, BasicSystemAccountField field)
        {
            return account != null && field != null && account.Id > 0 && account.Number.StartsWith(field.Prefix, StringComparison.Ordinal)
                && (field.IsParent ? account.Type == "رئيسي" && account.Level >= 3 : account.Type == "فرعي");
        }

        public static List<BasicSystemAccount> Filter(IEnumerable<BasicSystemAccount> accounts, BasicSystemAccountField field)
        {
            return accounts.Where(a => IsAllowed(a, field)).OrderBy(a => a.Number, StringComparer.Ordinal)
                .ThenBy(a => a.Name, StringComparer.CurrentCulture).ToList();
        }

        public static void Save(IDictionary<string, string> values)
        {
            if (values == null) throw new ArgumentNullException("values");
            int? places = null;
            if (values.TryGetValue("DisplayDecimalPlaces", out string precision))
            {
                if (!int.TryParse(precision, out int parsed) || parsed < 0 || parsed > 9)
                    throw new ArgumentOutOfRangeException("DisplayDecimalPlaces");
                places = parsed;
            }
            bool? matchAnywhere = null;
            if (values.TryGetValue(AccountSearchSetting, out string accountSearch))
            {
                if (!bool.TryParse(accountSearch, out bool parsed)) throw new ArgumentOutOfRangeException(AccountSearchSetting);
                matchAnywhere = parsed;
            }
            using (var connection = Open())
            {
                EnsureSchema(connection);
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        var accounts = ReadAccounts(connection, transaction);
                        using (var command = Command(connection, transaction, "UPDATE dbo.tblBasicSystemSettings SET " +
                            string.Join(",", fields.Select((f, i) => f.Column + "=@p" + i)) +
                            ",DisplayDecimalPlaces=COALESCE(@places,DisplayDecimalPlaces)," +
                            "AccountSearchMatchAnywhere=COALESCE(@matchAnywhere,AccountSearchMatchAnywhere),UpdatedAt=GETDATE() WHERE id=1"))
                        {
                            command.Parameters.Add("@places", SqlDbType.TinyInt).Value = (object)places ?? DBNull.Value;
                            command.Parameters.Add("@matchAnywhere", SqlDbType.Bit).Value = (object)matchAnywhere ?? DBNull.Value;
                            for (int i = 0; i < fields.Length; i++)
                            {
                                string number;
                                values.TryGetValue(fields[i].Column, out number);
                                number = (number ?? "").Trim();
                                if (number.Length > 0 && !accounts.Any(a => a.Number == number && IsAllowed(a, fields[i])))
                                    throw new ArgumentException("الحساب المحدد غير صالح لحقل: " + fields[i].Caption + ". حدّث الحسابات ثم أعد الاختيار.");
                                command.Parameters.Add("@p" + i, SqlDbType.NVarChar, 150).Value = number.Length == 0 ? (object)DBNull.Value : number;
                            }
                            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("لم يتم حفظ التهيئة الأساسية.");
                        }
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }
    }
}
