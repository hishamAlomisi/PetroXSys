using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace dataAcess.Presentation
{
    public static class PresentationDefaults
    {
        private static readonly Lazy<XDocument> profile = new Lazy<XDocument>(ReadProfile);

        private static XDocument ReadProfile()
        {
            using (var stream = typeof(PresentationDefaults).Assembly.GetManifestResourceStream("PetroX.PresentationDefaults.xml"))
            using (var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 262144 }))
                return XDocument.Load(reader);
        }

        public static string DisplaySettingsJson => profile.Value.Root.Element("DisplaySettingsJson").Value;

        public static string[] NavigationOrder(string screen)
        {
            var saved = profile.Value.Root.Element("Navigation").Elements("screen")
                .SingleOrDefault(element => (string)element.Attribute("key") == screen);
            return saved == null ? Array.Empty<string>() : saved.Elements("field")
                .OrderBy(element => (int)element.Attribute("position"))
                .Select(element => (string)element.Attribute("key")).ToArray();
        }

        public static XElement GridColumns(string grid)
        {
            var saved = profile.Value.Root.Element("Grids").Elements("grid")
                .SingleOrDefault(element => (string)element.Attribute("key") == grid);
            return saved == null ? new XElement("columns") : new XElement(saved.Element("columns"));
        }

        public static Task SeedMissingAsync(SqlConnection connection) => RepairMissingAsync(connection);

        internal static async Task<bool> RepairMissingAsync(SqlConnection connection)
        {
            const string sql = @"
DECLARE @lockResult int, @changed bit=0;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.PresentationDefaults.2026-12-06',
    @LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
IF @lockResult<0
BEGIN
    RAISERROR(N'تعذر إضافة إعدادات العرض الافتراضية.',16,1);
    RETURN;
END;

UPDATE dbo.tblPresentationDefaults SET SettingsXml=@profile
WHERE ProfileKey=@version AND CONVERT(nvarchar(max),SettingsXml)<>CONVERT(nvarchar(max),@profile);
IF @@ROWCOUNT>0 SET @changed=1;
IF NOT EXISTS(SELECT 1 FROM dbo.tblPresentationDefaults WHERE ProfileKey=@version)
BEGIN
    INSERT dbo.tblPresentationDefaults(ProfileKey,SettingsXml) VALUES(@version,@profile);
    SET @changed=1;
END;
IF NOT EXISTS(SELECT 1 FROM dbo.tblDisplaySettings WHERE ID=1)
BEGIN
    INSERT dbo.tblDisplaySettings(ID,SettingsJson,Revision,UpdatedUtc,UpdatedByUserID)
    VALUES(1,@profile.value('(/PetroXPresentationDefaults/DisplaySettingsJson/text())[1]','nvarchar(max)'),1,GETUTCDATE(),NULL);
    SET @changed=1;
END;

INSERT dbo.tblScreenNavigationOrder(ScreenKey,FieldKey,SortOrder,UpdatedByUserID)
SELECT screen.node.value('@key','nvarchar(180)'),field.node.value('@key','nvarchar(240)'),field.node.value('@position','int'),NULL
FROM @profile.nodes('/PetroXPresentationDefaults/Navigation/screen') AS screen(node)
CROSS APPLY screen.node.nodes('field') AS field(node)
WHERE NOT EXISTS(SELECT 1 FROM dbo.tblScreenNavigationOrder AS saved
    WHERE saved.ScreenKey=screen.node.value('@key','nvarchar(180)'));
IF @@ROWCOUNT>0 SET @changed=1;
SELECT @changed;";
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            using (var command = new SqlCommand(sql, connection, transaction) { CommandTimeout = 90 })
            {
                command.Parameters.Add("@profile", SqlDbType.Xml).Value = profile.Value.ToString(SaveOptions.DisableFormatting);
                command.Parameters.Add("@version", SqlDbType.NVarChar, 80).Value = (string)profile.Value.Root.Attribute("version");
                bool changed = Convert.ToBoolean(await command.ExecuteScalarAsync().ConfigureAwait(false));
                transaction.Commit();
                return changed;
            }
        }
    }
}
