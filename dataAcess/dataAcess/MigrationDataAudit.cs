using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace dataAcess
{
    // Postconditions which are not expressed by CREATE TABLE, indexes or a module definition.
    internal static class MigrationDataAudit
    {
        internal const string BranchKey = "Maintenance/002-branch-data.sql";
        private const string StationSales = "Station/002-station-tank-daily-sales.sql";
        private const string Overflow = "Station/006-tank-capacity-overflow.sql";
        private const string Navigation = "System/013-screen-navigation-fields.sql";
        private const string PrintIdentity = "System/007-print-identity.sql";
        private const string Permissions = "IF OBJECT_ID(N'dbo.tblPermissions'";
        private const string MissingBranch = @"NOT EXISTS (
SELECT 1 FROM sys.columns c JOIN sys.default_constraints d ON d.object_id=c.default_object_id
WHERE c.object_id=OBJECT_ID(QUOTENAME(t.schema_name)+'.'+QUOTENAME(t.table_name)) AND c.name=N'BranchID'
  AND c.system_type_id=TYPE_ID('bigint') AND c.is_nullable=0
  AND LOWER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(d.definition,'[',''),']',''),'(',''),')',''),' ',''))=
      'coalescedbo.petroxcurrentbranchid,'+CONVERT(varchar(20),t.historical_branch)
  AND EXISTS (SELECT 1 FROM sys.foreign_key_columns k JOIN sys.foreign_keys f ON f.object_id=k.constraint_object_id
      WHERE k.parent_object_id=c.object_id AND k.parent_column_id=c.column_id AND k.referenced_object_id=OBJECT_ID(N'dbo.tblBranches')
        AND COL_NAME(k.referenced_object_id,k.referenced_column_id)='ID' AND f.is_disabled=0 AND f.is_not_trusted=0))";

        internal static bool IsDataConversion(string key) => key == Navigation || key == PrintIdentity;

        internal static string Check(string key, string sql, string branchBatch)
        {
            switch (key)
            {
                case "Maintenance/013-operation-history.sql":
                    return "EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.tblHistory') AND name IN (N'columnsname',N'Description',N'DescriptionNew') AND (system_type_id<>231 OR max_length<>-1))";
                case "Maintenance/014-reference-history.sql":
                    // These triggers are generated for the columns available at installation time.
                    // Recheck optional tables and restore missing or disabled triggers on update.
                    int targets = sql.IndexOf("DECLARE @targets TABLE", StringComparison.Ordinal);
                    int fields = sql.IndexOf("DECLARE @source sysname", targets, StringComparison.Ordinal);
                    return sql.Substring(targets, fields-targets) + @"
SELECT CASE WHEN EXISTS (
    SELECT 1 FROM @targets t JOIN sys.columns c ON c.object_id=OBJECT_ID(N'dbo.'+QUOTENAME(t.SourceName),N'U')
        AND c.name=N'ID' AND c.system_type_id IN (48,52,56,127,106,108)
    WHERE EXISTS (SELECT 1 FROM @fields f JOIN sys.columns v ON v.object_id=c.object_id AND v.name=f.FieldName
        WHERE f.SourceName=t.SourceName AND f.Mode<>'a' AND v.is_computed=0 AND v.system_type_id NOT IN (34,35,99,189))
    AND NOT EXISTS (SELECT 1 FROM sys.triggers tr WHERE tr.parent_id=c.object_id AND tr.is_disabled=0
        AND tr.name=N'TR_'+t.SourceName+N'_ReferenceHistory')) THEN 1 ELSE 0 END";
                case "Maintenance/015-user-and-news-history.sql":
                    return @"OBJECT_ID(N'dbo.tbl_newsBar',N'U') IS NOT NULL AND NOT EXISTS (
                        SELECT 1 FROM sys.triggers WHERE object_id=OBJECT_ID(N'dbo.TR_tbl_newsBar_ReferenceHistory') AND is_disabled=0)";
                case "System/001-basic-settings.sql":
                case "System/012-basic-settings-installer.sql":
                    return "NOT EXISTS (SELECT 1 FROM dbo.tblBasicSystemSettings WHERE id=1)";
                case "System/002-dashboard-configuration.sql":
                    return "NOT EXISTS (SELECT 1 FROM dbo.tblDashboardConfigurationState WHERE ID=1 AND Seeded=1)";
                case "System/010-adopted-presentation-defaults.sql":
                    return "NOT EXISTS (SELECT 1 FROM dbo.tblPresentationDefaults WHERE ProfileKey=N'2026-12-06') OR NOT EXISTS (SELECT 1 FROM dbo.tblDisplaySettings WHERE ID=1)";
                case "Accounting/002-suspended-accounts.sql":
                    return "EXISTS (SELECT 1 FROM dbo.tblAccountsGroups WHERE ID=6 AND AccountsGroupName=N'مجموعة حسابات المركز الرئيسي')";
                case "Accounting/003-daily-sale-journal-notes.sql":
                    return "EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.tblEntriesDetails') AND name='Notes' AND system_type_id IN (167,231) AND max_length<>-1)";
                case "Accounting/006-branch-directory.sql":
                    return "NOT EXISTS (SELECT 1 FROM dbo.tblBranches WHERE ID=1 AND BranchNameArabic IS NOT NULL) OR NOT EXISTS " +
                        "(SELECT 1 FROM dbo.tblBranches b JOIN dbo.tblAccounts a ON a.ID=b.AccountID WHERE b.ID<>1 AND a.FatherNumber='1221' AND b.BranchNameArabic=N'المركز الرئيسي')";
                case "Accounting/007-user-branches.sql":
                    return "NOT EXISTS (SELECT 1 FROM sys.extended_properties WHERE class=1 AND major_id=OBJECT_ID(N'dbo.tblUsersBranches') AND minor_id=0 AND name=N'PetroX.InitialUsersSeeded') OR EXISTS " +
                        "(SELECT 1 FROM dbo.tblUsers u LEFT JOIN dbo.tblBranches b ON b.ID=u.DefaultBranchID WHERE u.DefaultBranchAccountID<>b.AccountID OR " +
                        "(u.DefaultBranchAccountID IS NULL AND b.AccountID IS NOT NULL) OR (u.DefaultBranchAccountID IS NOT NULL AND b.AccountID IS NULL))";
                case "Accounting/009-branch-directory-integrity.sql":
                    return "(SELECT COUNT(*) FROM dbo.tblBranches WHERE IsProtected=1)<>2 OR NOT EXISTS (SELECT 1 FROM dbo.tblBranches WHERE ID=1 AND IsProtected=1)";
                case StationSales:
                    return @"NOT EXISTS (SELECT 1 FROM dbo.tblStation_TankConsumptionSyncStatus WHERE id=1 AND migrationComplete=1)
OR OBJECT_ID(N'dbo.trgStation_TankPumpStartHistory',N'TR') IS NOT NULL
OR EXISTS (SELECT 1 FROM dbo.tblStation_TankSaleOrigin o LEFT JOIN dbo.tblStation_TankSaleBillBoundary b ON b.st_EntryID=o.st_EntryID
           WHERE o.algorithmVersion=1 AND COALESCE(o.historyCeilingID,b.historyCeilingID,o.linkID) IS NOT NULL)
OR EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.tblStation_TankMovements') AND name='quantityLiters' AND precision=18 AND scale=3)";
                case Overflow:
                    return "OBJECT_ID(N'dbo.CK_tblStation_Tanks_availableLiters',N'C') IS NOT NULL OR NOT EXISTS (SELECT 1 FROM sys.columns " +
                        "WHERE object_id=OBJECT_ID(N'dbo.tblStation_TankMovements') AND name='quantityLiters' AND precision=28 AND scale=9)";
                case "Maintenance/001-trial-balance-view-prerequisite.sql":
                    return "OBJECT_ID(N'dbo.vewTrialBalance',N'V') IS NULL";
                case BranchKey:
                    int start = branchBatch.IndexOf("DECLARE @tables TABLE", StringComparison.Ordinal);
                    int end = branchBatch.IndexOf("DECLARE @schema sysname", start, StringComparison.Ordinal);
                    return branchBatch.Substring(start,end-start) + "\nSELECT CASE WHEN EXISTS (SELECT 1 FROM @tables t WHERE " + MissingBranch + ") THEN 1 ELSE 0 END";
                case "Maintenance/000-retire-legacy-branches-and-gold.sql":
                case "Maintenance/001-retire-unused-schema.sql":
                    var retired = Regex.Matches(sql, @"\('([UVP])',\s*N'(\w+)'\)").Cast<Match>().Select(m =>
                        "OBJECT_ID(N'dbo." + m.Groups[2].Value + "',N'" + m.Groups[1].Value + "') IS NOT NULL");
                    string legacy = key.Contains("/000-") ?
                        "EXISTS (SELECT 1 FROM dbo.tblPermissions WHERE ObjectName IN (N'frm_buy_currenciesCash',N'frm_Sell_currenciesCash',N'frm_SellsAndBuyCashReports')) OR EXISTS (SELECT 1 FROM dbo.tbl_Accounts_permessions WHERE fathernumber IN ('12371','4121','4122')) OR CHARINDEX('''buygold''',OBJECT_DEFINITION(OBJECT_ID(N'dbo.sp_AddSellbuycurrency2')))>0" :
                        "EXISTS (SELECT 1 FROM dbo.tblPermissions WHERE ObjectName IN (N'frm_AccountingReport',N'frm_DeliveringTransfers'))";
                    return string.Join(" OR ", retired.Concat(new[] { legacy }));
                default:
                    return null;
            }
        }

        internal static string PrepareBatch(string key, string sql, TSqlFragment fragment, out string permissionSeed)
        {
            permissionSeed = null;
            if (key.StartsWith("Accounting/",StringComparison.Ordinal) && sql.IndexOf(Permissions, StringComparison.Ordinal) >= 0)
            {
                // Older bodies use six positional values. A local extension with a default
                // must not change how those six permission fields are written.
                sql = Regex.Replace(sql, @"(?i)\bINSERT\s+dbo\.tblPermissions\b(?!\s*\()",
                    "INSERT dbo.tblPermissions(ObjectName,TheValues,objectArabic,valueArabic,thecode,images)");
                // Keep the original script bytes for historical migration receipts. Subsequent
                // repairs must never bring retired control grants back after the branch upgrade.
                int start = sql.LastIndexOf(Permissions, StringComparison.Ordinal);
                permissionSeed = "IF OBJECT_ID(N'dbo.tblPermissionCatalog',N'U') IS NULL\n" + sql.Substring(start);
                sql = sql.Substring(0, start) + permissionSeed;
            }
            if (key == BranchKey && sql.Contains("DECLARE branch_tables CURSOR"))
            {
                sql = sql.Replace("FROM @tables ORDER BY", "FROM @tables AS t WHERE " + MissingBranch + " ORDER BY");
                const string addFk = "SET @sql=N'ALTER TABLE '+@name+N' WITH CHECK ADD CONSTRAINT '+QUOTENAME(@fk_name)";
                sql = sql.Replace(addFk, @"IF OBJECT_ID(QUOTENAME(@schema)+'.'+QUOTENAME(@fk_name),'F') IS NOT NULL
BEGIN SET @sql=N'ALTER TABLE '+@name+N' DROP CONSTRAINT '+QUOTENAME(@fk_name); EXEC sys.sp_executesql @sql; END;
        " + addFk);
            }
            if (key == Overflow)
                sql += @"
IF OBJECT_ID(N'dbo.CK_tblStation_Tanks_nonnegativeAvailable',N'C') IS NOT NULL AND OBJECT_ID(N'dbo.CK_tblStation_Tanks_availableLiters',N'C') IS NOT NULL
    ALTER TABLE dbo.tblStation_Tanks DROP CONSTRAINT CK_tblStation_Tanks_availableLiters;";
            if (key == "Accounting/009-branch-directory-integrity.sql" && sql.Contains("DECLARE @headOffice"))
            {
                sql = sql.Replace("IF NOT EXISTS (SELECT 1 FROM dbo.tblBranches WHERE IsProtected=1)",
                    "IF (SELECT COUNT(*) FROM dbo.tblBranches WHERE IsProtected=1)<2")
                    .Replace("UPDATE dbo.tblBranches SET IsProtected=1 WHERE ID IN (1,@headOffice);", @"
    IF EXISTS (SELECT 1 FROM dbo.tblBranches WHERE IsProtected=1 AND ID NOT IN (1,@headOffice))
        BEGIN RAISERROR(N'تعذّر تحديد الفرعين المحميين من سجلات الفروع.',16,1); RETURN; END;
    DECLARE @enabled bit=(SELECT 1 FROM sys.triggers WHERE object_id=OBJECT_ID(N'dbo.TR_tblBranches_ProtectDirectory') AND is_disabled=0);
    IF @enabled=1 EXEC(N'DISABLE TRIGGER dbo.TR_tblBranches_ProtectDirectory ON dbo.tblBranches');
    UPDATE dbo.tblBranches SET IsProtected=1 WHERE ID IN (1,@headOffice) AND IsProtected=0;
    IF @enabled=1 EXEC(N'ENABLE TRIGGER dbo.TR_tblBranches_ProtectDirectory ON dbo.tblBranches');");
            }
            if (key == "System/002-dashboard-configuration.sql")
            {
                var seeds = new DashboardSeeds();
                fragment.Accept(seeds);
                foreach (var seed in seeds.Guards.OrderByDescending(x => x.Key)) sql = sql.Insert(seed.Key,seed.Value);
                if (seeds.Guards.Count != 0)
                {
                    // A surviving seed marker belongs to the old table. A user's existing dashboard can legitimately be empty.
                    sql = "DECLARE @restoreDashboardItems bit=CASE WHEN OBJECT_ID(N'dbo.tblDashboardItems',N'U') IS NULL THEN 1 ELSE 0 END;\n" +
                        Regex.Replace(sql, @"\bAND\s+Seeded\s*=\s*0\b", "AND (Seeded=0 OR @restoreDashboardItems=1)", RegexOptions.IgnoreCase);
                }
            }
            if (key == Navigation)
            {
                var statements = ((TSqlScript)fragment).Batches.SelectMany(batch => batch.Statements)
                    .Where(stmt => stmt is UpdateStatement || stmt is DeleteStatement).OrderByDescending(stmt => stmt.StartOffset);
                foreach (var statement in statements)
                    sql = sql.Insert(statement.StartOffset + statement.FragmentLength, "; IF @@ROWCOUNT>0 SET @changed=1;\n");
            }
            if (key == PrintIdentity)
            {
                sql = sql.Replace(") UPDATE t SET '+@col+N'=m.NewValue'+@match",
                    ") BEGIN UPDATE t SET '+@col+N'=m.NewValue'+@match+N'; IF @@ROWCOUNT>0 SET @changed=1; END'")
                    .Replace("N'@phone bit',@phone=@printPhone", "N'@phone bit,@changed bit OUTPUT',@phone=@printPhone,@changed=@changed OUTPUT");
            }
            return sql;
        }

        private sealed class DashboardSeeds : TSqlFragmentVisitor
        {
            internal readonly Dictionary<int,string> Guards = new Dictionary<int,string>();
            public override void ExplicitVisit(InsertStatement node)
            {
                var insert = node.InsertSpecification;
                if (!((insert.Target as NamedTableReference)?.SchemaObject.BaseIdentifier.Value == "tblDashboardItems") ||
                    !(insert.InsertSource is ValuesInsertSource values)) return;
                int index = insert.Columns.ToList().FindIndex(c => c.MultiPartIdentifier.Identifiers.Last().Value == "BuiltinKey");
                if (index >= 0 && values.RowValues.Single().ColumnValues[index] is StringLiteral key)
                    Guards.Add(node.StartOffset,"IF NOT EXISTS (SELECT 1 FROM dbo.tblDashboardItems WHERE BuiltinKey=" + MigrationTableAudit.Literal(key.Value) + ")\n");
            }
        }
    }
}
