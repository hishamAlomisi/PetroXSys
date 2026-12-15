using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace dataAcess.Properties
{
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.14.0.0")]
	public sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

		public static Settings Default => defaultInstance;

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("HGSK")]
		public string ourKey
		{
			get
			{
				return (string)this["ourKey"];
			}
			set
			{
				this["ourKey"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("HoloGramSoft2022")]
		public string outProperty
		{
			get
			{
				return (string)this["outProperty"];
			}
			set
			{
				this["outProperty"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("backUp")]
		public string databaseType
		{
			get
			{
				return (string)this["databaseType"];
			}
			set
			{
				this["databaseType"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("master")]
		public string database
		{
			get
			{
				return (string)this["database"];
			}
			set
			{
				this["database"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("false")]
		public string readyx
		{
			get
			{
				return (string)this["readyx"];
			}
			set
			{
				this["readyx"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("true;")]
		public string databaseAuth
		{
			get
			{
				return (string)this["databaseAuth"];
			}
			set
			{
				this["databaseAuth"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue(".\\hologram")]
		public string server
		{
			get
			{
				return (string)this["server"];
			}
			set
			{
				this["server"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("hologram")]
		public string password
		{
			get
			{
				return (string)this["password"];
			}
			set
			{
				this["password"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("sa")]
		public string databaseUser
		{
			get
			{
				return (string)this["databaseUser"];
			}
			set
			{
				this["databaseUser"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("")]
		public string currentUser
		{
			get
			{
				return (string)this["currentUser"];
			}
			set
			{
				this["currentUser"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("967775288883")]
		public string ourContact
		{
			get
			{
				return PetroX.Printing.PrintIdentity.Upgrade("Telephone", (string)this["ourContact"]);
			}
			set
			{
				this["ourContact"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("خبراء سوفت")]
		public string arabicName
		{
			get
			{
				return (string)this["arabicName"];
			}
			set
			{
				this["arabicName"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("Experts Soft")]
		public string englishName
		{
			get
			{
				return (string)this["englishName"];
			}
			set
			{
				this["englishName"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("اليمن - صنعاء - شارع الخمسين")]
		public string arabicAddress
		{
			get
			{
				return (string)this["arabicAddress"];
			}
			set
			{
				this["arabicAddress"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("Yemen - Sana'a - 50th Street")]
		public string englishAddress
		{
			get
			{
				return (string)this["englishAddress"];
			}
			set
			{
				this["englishAddress"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("967775288883")]
		public string tell
		{
			get
			{
				return PetroX.Printing.PrintIdentity.Upgrade("Telephone", (string)this["tell"]);
			}
			set
			{
				this["tell"] = value;
			}
		}

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("")]
		public string reportImage
		{
			get
			{
				return (string)this["reportImage"];
			}
			set
			{
				this["reportImage"] = value;
			}
		}
	}
}
