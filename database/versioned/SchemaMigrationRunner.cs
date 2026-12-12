#nullable disable
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace PetroX.Database
{
    // Used by both the API and the desktop updater. Keys and UTF-8 text hashes
    // retain compatibility with receipts written by earlier API releases.
    internal static class SchemaMigrationRunner
    {
        private const string Prefix = "PetroX.Migrations/";
        internal static Dictionary<string, Func<string>> EmbeddedScripts()
        {
            var assembly = typeof(SchemaMigrationRunner).Assembly;
            return assembly.GetManifestResourceNames().Where(name => name.StartsWith(Prefix, StringComparison.Ordinal))
                .ToDictionary(name => name.Substring(Prefix.Length).Replace('\\', '/'), name => (Func<string>)(() =>
                {
                    using (var stream = assembly.GetManifestResourceStream(name))
                    using (var reader = new StreamReader(stream, Encoding.UTF8, true)) return reader.ReadToEnd();
                }), StringComparer.Ordinal);
        }

        private const string Lock = @"DECLARE @result int;
EXEC @result=sys.sp_getapplock @Resource=N'petrox-api:schema-migrations',
     @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=60000;
IF @result<0 RAISERROR(N'تعذر الحصول على قفل تحديث قاعدة البيانات.',16,1);";
        private const string Prepare = @"IF SCHEMA_ID(N'petrox_api') IS NULL EXEC(N'CREATE SCHEMA petrox_api AUTHORIZATION dbo');
IF OBJECT_ID(N'petrox_api.SchemaMigrations',N'U') IS NULL
    CREATE TABLE petrox_api.SchemaMigrations(Name nvarchar(240) NOT NULL PRIMARY KEY, ContentHash binary(32) NOT NULL, AppliedUtc datetime2 NOT NULL);";
        private static readonly Regex BatchSeparator = new Regex(@"^[ \t]*GO[ \t]*(?:--[^\r\n]*)?\r?$",
            RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);

        internal const string CheckTarget = @"SELECT CASE WHEN DB_ID()>4
AND OBJECT_ID(N'dbo.tblAccounts',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblMaterials',N'U') IS NOT NULL
AND OBJECT_ID(N'dbo.tblEntriesDetails',N'U') IS NOT NULL THEN 1 ELSE 0 END";

        internal static IEnumerable<string> OrderedKeys(IEnumerable<string> names) =>
            names.OrderBy(Order).ThenBy(key => key, StringComparer.Ordinal);

        internal static IEnumerable<string> Batches(string sql) =>
            BatchSeparator.Split(sql).Where(value => !string.IsNullOrWhiteSpace(value));

        private static int Order(string key)
        {
            if (!key.Contains("/")) return 0;
            if (key.StartsWith("System/", StringComparison.Ordinal)) return 1;
            if (key.StartsWith("Accounting/", StringComparison.Ordinal)) return 2;
            if (key.StartsWith("Station/", StringComparison.Ordinal)) return 3;
            return 4;
        }

        private static DbCommand Command(DbConnection connection, DbTransaction transaction, string sql)
        {
            var command = connection.CreateCommand();
            command.CommandText = sql;
            command.CommandTimeout = 180;
            command.Transaction = transaction;
            return command;
        }

        private static void Bind(DbCommand command, string name, DbType type, int size, object value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.DbType = type;
            parameter.Size = size;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }

        internal static Task<int> ApplyAsync(DbConnection connection, IEnumerable<string> names,
            Func<string,string> read, IProgress<string> progress, CancellationToken token)
            => ApplyMigrationsAsync(connection, names, read, progress, token, null, requireMatchingHash: true);

        internal delegate Task<bool> Reconcile(string key, DbTransaction transaction, bool recorded, CancellationToken token);

        internal static Task<int> ApplyVerifiedAsync(DbConnection connection, IEnumerable<string> names,
            Func<string,string> read, IProgress<string> progress, CancellationToken token, Reconcile reconcile)
            => ApplyMigrationsAsync(connection, names, read, progress, token, reconcile, requireMatchingHash: false);

        private static async Task<int> ApplyMigrationsAsync(DbConnection connection, IEnumerable<string> names,
            Func<string,string> read, IProgress<string> progress, CancellationToken token, Reconcile reconcile, bool requireMatchingHash)
        {
            string[] keys = OrderedKeys(names).ToArray();
            if (keys.Length == 0) throw new InvalidDataException("حزمة تحديث قاعدة البيانات فارغة.");
            using (var target = Command(connection, null, CheckTarget))
                if (Convert.ToInt32(await target.ExecuteScalarAsync(token).ConfigureAwait(false)) != 1)
                    throw new InvalidOperationException("اختر قاعدة PetroX التي تحتوي على الجداول الأساسية أولاً.");

            int applied = 0;
            for (int i = 0; i < keys.Length; i++)
            {
                string key = keys[i];
                progress?.Report(key);
                token.ThrowIfCancellationRequested();
                string sql = read(key);
                byte[] hash;
                using (var sha = SHA256.Create()) hash = sha.ComputeHash(Encoding.UTF8.GetBytes(sql));
                using (var tx = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (var start = Command(connection, tx, i == 0 ? Lock + "\n" + Prepare : Lock))
                            await start.ExecuteNonQueryAsync(token).ConfigureAwait(false);
                        byte[] existing;
                        using (var check = Command(connection, tx, "SELECT ContentHash FROM petrox_api.SchemaMigrations WHERE Name=@name"))
                        {
                            Bind(check, "@name", DbType.String, 240, key);
                            existing = (byte[])await check.ExecuteScalarAsync(token).ConfigureAwait(false);
                        }
                        if (existing != null && !existing.SequenceEqual(hash))
                        {
                            if (requireMatchingHash)
                                throw new InvalidDataException("تغيّر محتوى تحديث سبق تطبيقه. يجب إصدار التغيير في ملف جديد.");

                            // Keep the original receipt and skip reconciliation against a different script.
                            tx.Commit();
                            continue;
                        }
                        bool repaired = false;
                        if (reconcile != null)
                            repaired = await reconcile(key, tx, existing != null, token).ConfigureAwait(false);
                        else if (existing == null)
                        {
                            foreach (string batch in Batches(sql))
                                using (var command = Command(connection, tx, batch))
                                    await command.ExecuteNonQueryAsync(token).ConfigureAwait(false);
                        }
                        if (existing == null)
                        {
                            using (var receipt = Command(connection, tx,
                                "INSERT petrox_api.SchemaMigrations(Name,ContentHash,AppliedUtc) VALUES(@name,@hash,SYSUTCDATETIME())"))
                            {
                                Bind(receipt, "@name", DbType.String, 240, key);
                                Bind(receipt, "@hash", DbType.Binary, 32, hash);
                                await receipt.ExecuteNonQueryAsync(token).ConfigureAwait(false);
                            }
                        }
                        tx.Commit();
                        if (existing == null || repaired) applied++;
                    }
                    catch (Exception ex) when (!(ex is OperationCanceledException))
                    {
                        // Dispose rolls back a pending transaction, including its receipt.
                        throw new InvalidOperationException("تعذّر تطبيق التحديث " + key + Environment.NewLine + ex.Message, ex);
                    }
                }
            }
            return applied;
        }
    }
}
