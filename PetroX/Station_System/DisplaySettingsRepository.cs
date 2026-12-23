using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;

namespace Station_System
{
    internal sealed class SharedDisplaySettings
    {
        internal DisplayPreferences Preferences;
        internal long Revision;
        internal DateTime UpdatedUtc;
    }

    /// <summary>A single database preference set used by desktop, web and API clients.</summary>
    internal static class DisplaySettingsRepository
    {
        private const string SchemaSql = @"
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lockResult int;
EXEC @lockResult = sys.sp_getapplock @Resource=N'PetroX.DisplaySettings.Schema.v1',
    @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=15000;
IF @lockResult < 0
BEGIN
    RAISERROR(N'تعذر تهيئة جدول إعدادات العرض.', 16, 1);
    ROLLBACK TRANSACTION;
    RETURN;
END;
IF OBJECT_ID(N'dbo.tblDisplaySettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblDisplaySettings
    (
        ID tinyint NOT NULL CONSTRAINT PK_tblDisplaySettings PRIMARY KEY,
        SettingsJson nvarchar(max) NOT NULL,
        Revision bigint NOT NULL CONSTRAINT DF_tblDisplaySettings_Revision DEFAULT(1),
        UpdatedUtc datetime NOT NULL CONSTRAINT DF_tblDisplaySettings_UpdatedUtc DEFAULT(GETUTCDATE()),
        UpdatedByUserID bigint NULL,
        CONSTRAINT CK_tblDisplaySettings_Singleton CHECK(ID=1),
        CONSTRAINT CK_tblDisplaySettings_Revision CHECK(Revision>0)
    );
END;
COMMIT TRANSACTION;";

        internal static string DatabaseKey => KeyFor(dataAcess.dataAccessLayer.con);

        internal static string KeyFor(SqlConnection template) =>
            template == null ? null : template.DataSource + "\n" + template.Database;

        private static SqlConnection Open(SqlConnection template)
        {
            if (template == null) throw new InvalidOperationException("لم يُضبط اتصال قاعدة البيانات.");
            // Cloning preserves a SQL password after the shared DAL connection has been opened.
            var connection = (SqlConnection)((ICloneable)template).Clone();
            try { dataAcess.BranchDatabase.Open(connection); return connection; }
            catch { connection.Dispose(); throw; }
        }

        private static void EnsureSchema(SqlConnection connection)
        {
            using (var command = new SqlCommand(SchemaSql, connection) { CommandTimeout = 30 }) command.ExecuteNonQuery();
        }

        internal static string Serialize(DisplayPreferences preferences)
        {
            preferences.ValidateStored();
            return new JavaScriptSerializer { MaxJsonLength = 65536, RecursionLimit = 8 }.Serialize(preferences);
        }

        internal static DisplayPreferences Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json.Length > 65536) throw new ArgumentException("إعدادات العرض المشتركة غير صالحة.");
            var preferences = new JavaScriptSerializer { MaxJsonLength = 65536, RecursionLimit = 8 }.Deserialize<DisplayPreferences>(json);
            if (preferences == null) throw new ArgumentException("إعدادات العرض المشتركة غير صالحة.");
            preferences.ValidateStored();
            return preferences;
        }

        internal static SharedDisplaySettings LoadOrMigrate(SqlConnection template, DisplayPreferences local, string userId)
        {
            using (var connection = Open(template))
            {
                EnsureSchema(connection);
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    SharedDisplaySettings result;
                    using (var command = new SqlCommand("SELECT SettingsJson,Revision,UpdatedUtc FROM dbo.tblDisplaySettings WITH (UPDLOCK,HOLDLOCK) WHERE ID=1;", connection, transaction))
                    using (var reader = command.ExecuteReader())
                        result = reader.Read() ? Read(reader) : null;
                    if (result == null)
                    {
                        using (var command = new SqlCommand("INSERT dbo.tblDisplaySettings(ID,SettingsJson,Revision,UpdatedUtc,UpdatedByUserID) VALUES(1,@json,1,GETUTCDATE(),@actor);", connection, transaction))
                        {
                            AddSettings(command, local, userId);
                            command.ExecuteNonQuery();
                        }
                        using (var command = new SqlCommand("SELECT SettingsJson,Revision,UpdatedUtc FROM dbo.tblDisplaySettings WHERE ID=1;", connection, transaction))
                        using (var reader = command.ExecuteReader()) { reader.Read(); result = Read(reader); }
                    }
                    transaction.Commit();
                    return result;
                }
            }
        }

        internal static SharedDisplaySettings ReadShared(SqlConnection template)
        {
            using (var connection = Open(template))
            using (var command = new SqlCommand("SELECT SettingsJson,Revision,UpdatedUtc FROM dbo.tblDisplaySettings WHERE ID=1;", connection))
            using (var reader = command.ExecuteReader()) return reader.Read() ? Read(reader) : null;
        }

        internal static SharedDisplaySettings Save(SqlConnection template, DisplayPreferences preferences, long expectedRevision, string userId)
        {
            using (var connection = Open(template))
            {
                EnsureSchema(connection);
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    long revision;
                    using (var command = new SqlCommand("SELECT Revision FROM dbo.tblDisplaySettings WITH (UPDLOCK,HOLDLOCK) WHERE ID=1;", connection, transaction))
                        revision = Convert.ToInt64(command.ExecuteScalar() ?? 0L);
                    if (revision != expectedRevision)
                        throw new InvalidOperationException("عُدّلت إعدادات العرض من جهاز آخر؛ أغلق شاشة الإعدادات وأعد فتحها قبل الحفظ.");
                    var history = revision == 0 ? null : dataAcess.OperationHistory.CaptureSettings(transaction, "إعدادات العرض", 1,
                        "SELECT SettingsJson [إعدادات العرض] FROM dbo.tblDisplaySettings WHERE ID=@id");
                    using (var command = new SqlCommand(revision == 0
                        ? "INSERT dbo.tblDisplaySettings(ID,SettingsJson,Revision,UpdatedUtc,UpdatedByUserID) VALUES(1,@json,1,GETUTCDATE(),@actor);"
                        : "UPDATE dbo.tblDisplaySettings SET SettingsJson=@json,Revision=Revision+1,UpdatedUtc=GETUTCDATE(),UpdatedByUserID=@actor WHERE ID=1;", connection, transaction))
                    {
                        AddSettings(command, preferences, userId); command.ExecuteNonQuery();
                    }
                    history?.Complete("تعديل");
                    SharedDisplaySettings result;
                    using (var command = new SqlCommand("SELECT SettingsJson,Revision,UpdatedUtc FROM dbo.tblDisplaySettings WHERE ID=1;", connection, transaction))
                    using (var reader = command.ExecuteReader()) { reader.Read(); result = Read(reader); }
                    transaction.Commit();
                    return result;
                }
            }
        }

        private static void AddSettings(SqlCommand command, DisplayPreferences preferences, string userId)
        {
            command.Parameters.Add("@json", SqlDbType.NVarChar, -1).Value = Serialize(preferences);
            long actor;
            command.Parameters.Add("@actor", SqlDbType.BigInt).Value = long.TryParse(userId, out actor) ? (object)actor : DBNull.Value;
        }

        private static SharedDisplaySettings Read(SqlDataReader reader)
        {
            return new SharedDisplaySettings { Preferences = Deserialize(reader.GetString(0)), Revision = reader.GetInt64(1),
                UpdatedUtc = DateTime.SpecifyKind(reader.GetDateTime(2), DateTimeKind.Utc) };
        }
    }
}
