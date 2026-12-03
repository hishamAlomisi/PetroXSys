#define TRACE
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml;
using Station_System.Properties;
using dataAcess.Properties;

namespace Station_System
{
	internal static class PetroXSettingsMigration
	{
		internal static void RestorePreviousSettings()
		{
			try
			{
				string filePath = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal).FilePath;
				if (File.Exists(filePath))
				{
					return;
				}
				string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Station_System");
				if (!Directory.Exists(path))
				{
					return;
				}
				IOrderedEnumerable<string> orderedEnumerable = Directory.GetDirectories(path, "Station_System.exe_Url_*").SelectMany((string folder) => Directory.GetFiles(folder, "user.config", SearchOption.AllDirectories)).OrderByDescending(File.GetLastWriteTimeUtc);
				foreach (string item in orderedEnumerable)
				{
					XmlDocument xmlDocument = new XmlDocument
					{
						XmlResolver = null
					};
					try
					{
						xmlDocument.Load(item);
					}
					catch (XmlException)
					{
						continue;
					}
					if (xmlDocument.SelectSingleNode("/configuration/userSettings/Station_System.Properties.Settings") == null)
					{
						continue;
					}
					Directory.CreateDirectory(Path.GetDirectoryName(filePath));
					File.Copy(item, filePath, overwrite: false);
					ConfigurationManager.RefreshSection("userSettings");
					Station_System.Properties.Settings.Default.Reload();
					dataAcess.Properties.Settings.Default.Reload();
					break;
				}
			}
			catch (Exception ex2) when (ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is ConfigurationErrorsException)
			{
				Trace.TraceWarning("PetroX could not migrate the legacy user configuration: " + ex2.Message);
			}
		}
	}
}
