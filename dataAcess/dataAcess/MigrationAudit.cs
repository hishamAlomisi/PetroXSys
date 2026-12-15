using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.SqlServer.TransactSql.ScriptDom;
using PetroX.Database;

namespace dataAcess
{
    internal sealed class MigrationAudit
    {
        private const string Settings = "SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;\n";
        private static readonly Regex ModuleHeader = new Regex(
            @"\A(?:\s|--[^\n]*(?:\n|\z)|/\*[\s\S]*?\*/)*(?<verb>CREATE|ALTER)\s+(?:PROC(?:EDURE)?|TRIGGER|FUNCTION|VIEW)\s+(?<name>(?:\[?\w+\]?\s*\.\s*)?\[?\w+\]?)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private sealed class Module
        {
            internal string Name, Body, Options;
            internal int Verb;
            internal string Definition(bool exists) => (exists ? "ALTER" : "CREATE") + Body.Substring(Verb);
            internal static Module Read(string sql, string options)
            {
                var match = ModuleHeader.Match(sql);
                if (!match.Success) return null;
                string name = Regex.Replace(match.Groups["name"].Value, @"[\[\]\s]", "");
                return new Module { Name = name.Contains(".") ? name : "dbo." + name, Body = sql,
                    Options = options, Verb = match.Groups["verb"].Index + match.Groups["verb"].Length };
            }

            internal async Task<bool> Ensure(DbTransaction tx, CancellationToken token)
            {
                const string lookup = @"SELECT m.definition,t.is_disabled,QUOTENAME(OBJECT_SCHEMA_NAME(t.parent_id))+'.'+QUOTENAME(OBJECT_NAME(t.parent_id)),
                    m.uses_ansi_nulls,m.uses_quoted_identifier FROM sys.sql_modules m LEFT JOIN sys.triggers t ON t.object_id=m.object_id
                    WHERE m.object_id=OBJECT_ID(@object)";
                bool exists, disabled = false, matches = false;
                string parent = null;
                using (var cmd = Command(tx, lookup))
                {
                    var parameter = cmd.CreateParameter();
                    parameter.ParameterName = "@object"; parameter.Value = Name; cmd.Parameters.Add(parameter);
                    using (var reader = await cmd.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        exists = await reader.ReadAsync(token).ConfigureAwait(false);
                        if (exists)
                        {
                            if (reader.IsDBNull(0)) throw new InvalidDataException("تعذّرت قراءة تعريف " + Name);
                            var installed = Read(reader.GetString(0), "");
                            matches = installed != null && Normalize(installed.Definition(false)) == Normalize(Definition(false)) &&
                                reader.GetBoolean(3) == !Options.Contains("ANSI_NULLS OFF") &&
                                reader.GetBoolean(4) == !Options.Contains("QUOTED_IDENTIFIER OFF");
                            disabled = !reader.IsDBNull(1) && reader.GetBoolean(1);
                            if (disabled) parent = reader.GetString(2);
                        }
                    }
                }
                if (!matches)
                    await Run(tx, Options + " EXEC(" + MigrationTableAudit.Literal(Definition(exists)) + ");", token).ConfigureAwait(false);
                if (disabled)
                    await Run(tx, "ENABLE TRIGGER " + Name + " ON " + parent, token).ConfigureAwait(false);
                return !matches || disabled;
            }
            private static string Normalize(string sql) => sql.Replace("\r\n","\n").Trim().TrimEnd(';').TrimEnd();
        }

        private sealed class Batch
        {
            internal string Sql;
            internal Module Module;
        }
        private sealed class Plan
        {
            internal readonly List<Batch> Batches = new List<Batch>();
            internal readonly MigrationTableAudit Schema = new MigrationTableAudit();
            internal readonly List<Module> Modules = new List<Module>();
            internal string PermissionSeed, DataCheck, BranchBatch;
        }
        private sealed class DynamicModules : TSqlFragmentVisitor
        {
            internal readonly List<Module> Items = new List<Module>();
            internal string Options;
            internal MigrationTableAudit Schema;
            public override void ExplicitVisit(ExecutableStringList node)
            {
                if (node.Strings.Count == 1 && node.Strings[0] is StringLiteral literal) Read(literal.Value);
            }
            public override void ExplicitVisit(ExecutableProcedureReference node)
            {
                if (string.Equals(node.ProcedureReference.ProcedureReference?.Name.BaseIdentifier.Value, "sp_executesql",StringComparison.OrdinalIgnoreCase)
                    && node.Parameters.FirstOrDefault()?.ParameterValue is StringLiteral literal) Read(literal.Value);
            }
            private void Read(string sql)
            {
                var module = Module.Read(sql, Options);
                if (module != null) Items.Add(module);
                else if (Regex.IsMatch(sql,@"^\s*ALTER\s+TABLE\b",RegexOptions.IgnoreCase))
                {
                    var ddl = new TSql100Parser(true).Parse(new StringReader(sql),out var errors);
                    if (errors.Count == 0) ddl.Accept(Schema);
                }
            }
        }

        private readonly Dictionary<string, Plan> plans = new Dictionary<string, Plan>(StringComparer.Ordinal);
        private readonly Dictionary<string, Module> latest = new Dictionary<string, Module>(StringComparer.OrdinalIgnoreCase);

        internal MigrationAudit(Dictionary<string,Func<string>> scripts)
        {
            foreach (string key in SchemaMigrationRunner.OrderedKeys(scripts.Keys))
            {
                var plan = new Plan();
                plans.Add(key, plan);
                string source = scripts[key]();
                bool quoted = true, ansi = true;
                foreach (string sql in SchemaMigrationRunner.Batches(source))
                {
                    string options = "SET ANSI_NULLS " + (ansi ? "ON" : "OFF") + "; SET QUOTED_IDENTIFIER " + (quoted ? "ON" : "OFF") + ";";
                    var batch = new Batch { Sql = sql, Module = Module.Read(sql, options) };
                    plan.Batches.Add(batch);
                    if (batch.Module != null) plan.Modules.Add(batch.Module);
                    else
                    {
                        var fragment = new TSql100Parser(quoted).Parse(new StringReader(sql), out var errors);
                        if (errors.Count != 0) throw new InvalidDataException("تعذّرت قراءة التحديث " + key + "\n" + errors[0].Message);
                        fragment.Accept(plan.Schema);
                        if (Regex.IsMatch(sql, @"(?im)^\s*SET\s+QUOTED_IDENTIFIER\s+(ON|OFF)"))
                            quoted = !Regex.IsMatch(sql, @"(?im)^\s*SET\s+QUOTED_IDENTIFIER\s+OFF");
                        if (Regex.IsMatch(sql, @"(?im)^\s*SET\s+ANSI_NULLS\s+(ON|OFF)"))
                            ansi = !Regex.IsMatch(sql, @"(?im)^\s*SET\s+ANSI_NULLS\s+OFF");
                        var nested = new DynamicModules { Schema = plan.Schema, Options = "SET ANSI_NULLS " + (ansi ? "ON" : "OFF") +
                            "; SET QUOTED_IDENTIFIER " + (quoted ? "ON" : "OFF") + ";" };
                        fragment.Accept(nested);
                        plan.Modules.AddRange(nested.Items);
                        batch.Sql = MigrationDataAudit.PrepareBatch(key, sql, fragment, out var permissionSeed);
                        if (permissionSeed != null) plan.PermissionSeed = permissionSeed;
                        if (key == MigrationDataAudit.BranchKey && sql.Contains("DECLARE branch_tables CURSOR"))
                            plan.BranchBatch = sql;
                    }
                }
                foreach (var module in plan.Modules) latest[module.Name] = module;
                plan.DataCheck = MigrationDataAudit.Check(key, source, plan.BranchBatch);
            }
            // This trigger only existed during the V1 station conversion.
            latest.Remove("dbo.trgStation_TankPumpStartHistory");
        }

        internal async Task<bool> ReconcileAsync(string key, DbTransaction tx, bool recorded, CancellationToken token)
        {
            var plan = plans[key];
            await Run(tx, Settings, token).ConfigureAwait(false);
            string tableChecks = plan.Schema.Sql;
            bool changed = await RepairParts(tx, tableChecks, token).ConfigureAwait(false);
            string missingTables = string.Join(" OR ",plan.Schema.Tables.Select(t => "OBJECT_ID(" + MigrationTableAudit.Literal(t) + ",N'U') IS NULL"));
            bool absent = await IsMissing(tx, missingTables, token).ConfigureAwait(false);
            bool pending = absent || await IsMissing(tx, plan.DataCheck, token).ConfigureAwait(false) || (!recorded && plan.DataCheck == null);
            if (pending)
            {
                foreach (var batch in plan.Batches)
                {
                    if (MigrationDataAudit.IsDataConversion(key))
                        await RepairParts(tx, batch.Sql, token).ConfigureAwait(false);
                    else if (batch.Module == null)
                        await Run(tx, batch.Sql, token).ConfigureAwait(false);
                    else
                        await batch.Module.Ensure(tx, token).ConfigureAwait(false);
                }
                await Run(tx, Settings, token).ConfigureAwait(false);
                await RepairParts(tx, tableChecks, token).ConfigureAwait(false);
                changed = true;
            }
            else if (plan.PermissionSeed != null)
            {
                changed |= await ChangedBySeed(tx, plan.PermissionSeed, token).ConfigureAwait(false);
            }
            else if (MigrationDataAudit.IsDataConversion(key))
            {
                changed |= await RepairParts(tx, plan.Batches.Single().Sql, token).ConfigureAwait(false);
            }

            if (key == BranchGrantStore.MigrationKey)
                changed |= await BranchGrantStore.SyncCatalogAsync(tx, token).ConfigureAwait(false);

            foreach (var module in plan.Modules)
                if (latest.TryGetValue(module.Name, out var owner) && ReferenceEquals(owner, module))
                    changed |= await module.Ensure(tx, token).ConfigureAwait(false);

            // An old installer can legitimately do nothing if a prerequisite is missing.
            // Only commit its receipt once its enduring postconditions hold.
            if (await IsMissing(tx, missingTables, token).ConfigureAwait(false) || await IsMissing(tx, plan.DataCheck, token).ConfigureAwait(false))
                throw new InvalidDataException("بقيت مكوّنات غير مكتملة بعد تنفيذ التحديث.");
            return changed;
        }

        private static async Task<bool> ChangedBySeed(DbTransaction tx, string sql, CancellationToken token)
        {
            const string count = "(SELECT COUNT_BIG(*) FROM dbo.tblPermissions)+(SELECT COUNT_BIG(*) FROM dbo.tblRols)";
            return await Flag(tx, "IF OBJECT_ID(N'dbo.tblPermissionCatalog',N'U') IS NOT NULL OR OBJECT_ID(N'dbo.tblPermissions',N'U') IS NULL OR OBJECT_ID(N'dbo.tblRols',N'U') IS NULL SELECT 0; ELSE BEGIN " +
                "DECLARE @before bigint=" + count + ";\n" + sql + "\nSELECT CASE WHEN @before<>" + count + " THEN 1 ELSE 0 END; END",token).ConfigureAwait(false);
        }
        private static Task<bool> IsMissing(DbTransaction tx, string condition, CancellationToken token) =>
            string.IsNullOrEmpty(condition) ? Task.FromResult(false) : Flag(tx,
                condition.StartsWith("DECLARE ",StringComparison.Ordinal) ? condition : "SELECT CASE WHEN " + condition + " THEN 1 ELSE 0 END",token);
        private static Task<bool> RepairParts(DbTransaction tx, string sql, CancellationToken token) =>
            string.IsNullOrWhiteSpace(sql) ? Task.FromResult(false) :
            Flag(tx, "DECLARE @changed bit=0,@trust nvarchar(1000),@defaultName sysname,@definition nvarchar(max);\n" + sql + "\nSELECT @changed;",token);
        private static async Task<bool> Flag(DbTransaction tx, string sql, CancellationToken token)
        {
            using (var cmd = Command(tx, sql))
                return Convert.ToInt32(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false)) != 0;
        }
        private static async Task Run(DbTransaction tx, string sql, CancellationToken token)
        {
            using (var cmd = Command(tx, sql)) await cmd.ExecuteNonQueryAsync(token).ConfigureAwait(false);
        }
        private static DbCommand Command(DbTransaction tx, string sql)
        {
            var cmd = tx.Connection.CreateCommand();
            cmd.Transaction = tx; cmd.CommandText = sql; cmd.CommandTimeout = 180;
            return cmd;
        }
    }
}
