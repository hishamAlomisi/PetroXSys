using System;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using PetroX.Database;

namespace dataAcess
{
    public static class DatabaseUpdate
    {
        public static async Task<int> ApplyAsync(SqlConnection connection, IProgress<string> progress = null)
        {
            var scripts = SchemaMigrationRunner.EmbeddedScripts();
            await connection.OpenAsync();
            int applied = await SchemaMigrationRunner.ApplyAsync(connection, scripts.Keys, key => scripts[key](), progress, CancellationToken.None);
            await BranchDatabase.RefreshInstallationAsync(connection, CancellationToken.None);
            if (applied > 0) ReferenceData.InvalidateAll();
            await Presentation.PresentationDefaults.SeedMissingAsync(connection);
            return applied;
        }
    }
}
