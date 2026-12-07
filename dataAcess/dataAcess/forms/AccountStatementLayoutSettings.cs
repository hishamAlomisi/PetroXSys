using System;
using System.IO;
using System.Security;
using System.Xml;
using System.Xml.Linq;

namespace dataAcess.forms
{
    internal static class AccountStatementLayoutSettings
    {
        internal static string DefaultPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PetroX", "AccountStatementLayout.xml");

        internal static bool Load(string path)
        {
            if (string.IsNullOrEmpty(path)) return true;
            try
            {
                return !bool.TryParse((string)XDocument.Load(path).Root?.Element("IncludeAccountTree"), out bool include) || include;
            }
            catch (IOException) { return true; }
            catch (UnauthorizedAccessException) { return true; }
            catch (SecurityException) { return true; }
            catch (XmlException) { return true; }
        }

        internal static void Save(string path, bool include)
        {
            if (string.IsNullOrEmpty(path)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                new XDocument(new XElement("AccountStatementLayout", new XElement("IncludeAccountTree", include))).Save(temporary);
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }
    }
}
