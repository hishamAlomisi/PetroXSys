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
        private const string SeedResource = "PetroX.Migrations/System/010-adopted-presentation-defaults.sql";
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

        public static async Task SeedMissingAsync(SqlConnection connection)
        {
            string sql;
            var assembly = typeof(PresentationDefaults).Assembly;
            string resource = assembly.GetManifestResourceNames().Single(name => name.Replace('\\', '/') == SeedResource);
            using (var stream = assembly.GetManifestResourceStream(resource))
            using (var reader = new StreamReader(stream)) sql = reader.ReadToEnd();
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            using (var command = new SqlCommand(sql, connection, transaction) { CommandTimeout = 90 })
            {
                await command.ExecuteNonQueryAsync().ConfigureAwait(false);
                transaction.Commit();
            }
        }
    }
}
