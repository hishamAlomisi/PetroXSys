using System;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using PetroX.Database;

namespace dataAcess
{
    public static class DatabaseUpdate
    {
        private static readonly Lazy<MigrationAudit> Audit = new Lazy<MigrationAudit>(() => new MigrationAudit(SchemaMigrationRunner.EmbeddedScripts()));

        public static string ReadMigration(string key) => SchemaMigrationRunner.EmbeddedScripts()[key]();

        public static string ResultMessage(int count) => count == 0 ? "قاعدة البيانات محدثة." :
            "قاعدة البيانات محدثة. عدد عمليات التطبيق والإصلاح " + count + ".";

        public static async Task<int> ApplyAsync(SqlConnection connection, IProgress<string> progress = null)
        {
            var scripts = SchemaMigrationRunner.EmbeddedScripts();
            await connection.OpenAsync().ConfigureAwait(false);
            int applied = await SchemaMigrationRunner.ApplyVerifiedAsync(connection, scripts.Keys, key => scripts[key](),
                progress, CancellationToken.None, Audit.Value.ReconcileAsync).ConfigureAwait(false);
            await BranchDatabase.RefreshInstallationAsync(connection, CancellationToken.None).ConfigureAwait(false);
            if (await Presentation.PresentationDefaults.RepairMissingAsync(connection).ConfigureAwait(false)) applied++;
            if (applied > 0) ReferenceData.InvalidateAll();
            return applied;
        }
    }
}
