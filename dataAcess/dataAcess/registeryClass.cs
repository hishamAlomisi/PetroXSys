using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.Devices;
using Microsoft.Win32;
using dataAcess.Properties;

namespace dataAcess
{
	public class registeryClass
	{
		private static Computer computer = new Computer();

		public static bool checkActivity()
		{
			try
			{
				if (getRegistingValue("enabled") != "true")
				{
					return false;
				}
				string registingValue = getRegistingValue("lastDate");
				string registingValue2 = getRegistingValue("daysCount");
				if (registingValue.Trim() == "" || registingValue2.Trim() == "")
				{
					return false;
				}
				DateTime dateTime = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", events.cultureInfo);
				int days = dateTime.Date.Subtract(DateTime.ParseExact(registingValue, "dd/MM/yyyy", events.cultureInfo)).Days;
				if (days != 0)
				{
					setRegistingValue("lastDate", dateTime.Date.ToString("dd/MM/yyyy"));
					setRegistingValue("daysCount", (dataTypes.getDouble(registingValue2.Trim()) - (double)Math.Abs(days)).ToString());
				}
				registingValue2 = getRegistingValue("daysCount");
				if (dataTypes.getDouble(registingValue2.Trim()) <= 0.0)
				{
					setRegistingValue("enabled", "false");
					msg.infMsg("لقد انتهت الفترة المحددة لاستخدام النظام\n\nــــــــــــــ\nالرجاء التواصل مع خبراء سوفت لحل مشكلتك\nــــــ\n" + Settings.Default.ourContact);
					return false;
				}
				return true;
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
				return false;
			}
		}

		public static string getPWD(string plainText)
		{
			if (plainText.Trim() == string.Empty)
			{
				return "";
			}
			byte[] iV = new byte[16];
			byte[] inArray;
			using (Aes aes = Aes.Create())
			{
				aes.Key = Encoding.UTF8.GetBytes(Settings.Default.outProperty);
				aes.IV = iV;
				Aes aes2 = aes;
				ICryptoTransform transform = aes2.CreateEncryptor(aes2.Key, aes.IV);
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
					{
						using (StreamWriter streamWriter = new StreamWriter(stream))
						{
							streamWriter.Write(plainText);
						}
						inArray = memoryStream.ToArray();
					}
				}
			}
			return Convert.ToBase64String(inArray);
		}

		public static string getDecPWD(string cipherText)
		{
			if (cipherText.Trim() == string.Empty)
			{
				return "";
			}
			byte[] iV = new byte[16];
			byte[] buffer = Convert.FromBase64String(cipherText);
			string result;
			using (Aes aes = Aes.Create())
			{
				aes.Key = Encoding.UTF8.GetBytes(Settings.Default.outProperty);
				aes.IV = iV;
				Aes aes2 = aes;
				ICryptoTransform transform = aes2.CreateDecryptor(aes2.Key, aes.IV);
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					using (CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read))
					{
						using (StreamReader streamReader = new StreamReader(stream2))
						{
							result = streamReader.ReadToEnd();
						}
					}
				}
			}
			return result;
		}

		public static void setRegistingValue(string key, string value, bool autoEncript = true, RegistryValueKind type = RegistryValueKind.String)
		{
			try
			{
				if (value.Trim() == string.Empty)
				{
					return;
				}
				if (!Registry.CurrentUser.GetSubKeyNames().Contains(Settings.Default.ourKey))
				{
					computer.Registry.CurrentUser.CreateSubKey(Settings.Default.ourKey);
				}
				if (Registry.CurrentUser.GetSubKeyNames().Contains(Settings.Default.ourKey))
				{
					using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(Settings.Default.ourKey, writable: true))
					{
						registryKey.SetValue(key, autoEncript ? getPWD(value) : value, type);
						registryKey.Close();
						return;
					}
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
		}

		public static string getRegistingValue(string key, bool autoEncript = true)
		{
			try
			{
				if (!Registry.CurrentUser.GetSubKeyNames().Contains(Settings.Default.ourKey))
				{
					computer.Registry.CurrentUser.CreateSubKey(Settings.Default.ourKey);
				}
				RegistryKey registryKey = computer.Registry.CurrentUser.OpenSubKey(Settings.Default.ourKey, writable: true);
				if (registryKey.GetValue(key) != null)
				{
					return autoEncript ? getDecPWD((registryKey.GetValue(key) ?? "").ToString()) : (registryKey.GetValue(key) ?? "").ToString();
				}
				return "";
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
			return "";
		}

		public static string getStringValue(object objects, bool withEncript = true, string firstValue = "")
		{
			try
			{
				if (objects != null)
				{
					return withEncript ? getDecPWD(objects.ToString()) : objects.ToString();
				}
			}
			catch
			{
				return firstValue;
			}
			return firstValue;
		}

		public static void setHeaderValues()
		{
			try
			{
				if (!Registry.CurrentUser.GetSubKeyNames().Contains(Settings.Default.ourKey))
				{
					computer.Registry.CurrentUser.CreateSubKey(Settings.Default.ourKey);
				}
				RegistryKey registryKey = computer.Registry.CurrentUser.OpenSubKey(Settings.Default.ourKey, writable: true);
				setRegistingValue("arabicAddress", Settings.Default.arabicAddress);
				setRegistingValue("arabicName", Settings.Default.arabicName);
				setRegistingValue("englishAddress", Settings.Default.englishAddress);
				setRegistingValue("englishName", Settings.Default.englishName);
				setRegistingValue("tell", Settings.Default.tell);
				setRegistingValue("reportImage", Settings.Default.reportImage, autoEncript: false);
				registryKey.Close();
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
		}

		private static string ReadPrintSetting(RegistryKey store, string key, string printKey, bool encrypted)
		{
			string value = getStringValue(store.GetValue(key), encrypted);
			string upgraded = PetroX.Printing.PrintIdentity.Upgrade(printKey, value);
			if (upgraded != value) setRegistingValue(key, upgraded, encrypted);
			return upgraded;
		}

		public static void initalSystemValues(bool withEncript = true)
		{
			try
			{
				if (!Registry.CurrentUser.GetSubKeyNames().Contains(Settings.Default.ourKey))
				{
					computer.Registry.CurrentUser.CreateSubKey(Settings.Default.ourKey);
				}
				RegistryKey registryKey = computer.Registry.CurrentUser.OpenSubKey(Settings.Default.ourKey, writable: true);
				if (registryKey.GetValue("server") == null)
				{
					setRegistingValue("database", Settings.Default.database);
					setRegistingValue("server", Settings.Default.server);
					setRegistingValue("databaseUser", Settings.Default.databaseUser);
					setRegistingValue("password", Settings.Default.password);
					setRegistingValue("databaseAuth", Settings.Default.databaseAuth);
					setRegistingValue("currentUser", Settings.Default.currentUser);
					setRegistingValue("readyx", Settings.Default.readyx);
					setRegistingValue("arabicAddress", Settings.Default.arabicAddress);
					setRegistingValue("arabicName", Settings.Default.arabicName);
					setRegistingValue("englishAddress", Settings.Default.englishAddress);
					setRegistingValue("englishName", Settings.Default.englishName);
					setRegistingValue("tell", Settings.Default.tell);
					setRegistingValue("reportImage", Settings.Default.reportImage, autoEncript: false);
				}
				else
				{
					Settings.Default.database = getStringValue(registryKey.GetValue("database"), withEncript);
					Settings.Default.server = getStringValue(registryKey.GetValue("server"), withEncript);
					Settings.Default.databaseUser = getStringValue(registryKey.GetValue("databaseUser"), withEncript);
					Settings.Default.password = getStringValue(registryKey.GetValue("password"), withEncript);
					Settings.Default.databaseAuth = getStringValue(registryKey.GetValue("databaseAuth"), withEncript);
					Settings.Default.currentUser = getStringValue(registryKey.GetValue("currentUser"), withEncript);
					Settings.Default.readyx = getStringValue(registryKey.GetValue("readyx"), withEncript);
					Settings.Default.arabicAddress = ReadPrintSetting(registryKey, "arabicAddress", "ArabicAddress", withEncript);
					Settings.Default.arabicName = ReadPrintSetting(registryKey, "arabicName", "ArabicName", withEncript);
					Settings.Default.englishAddress = ReadPrintSetting(registryKey, "englishAddress", "EnglishAddress", withEncript);
					Settings.Default.englishName = ReadPrintSetting(registryKey, "englishName", "EnglishName", withEncript);
					Settings.Default.tell = ReadPrintSetting(registryKey, "tell", "Telephone", withEncript);
					Settings.Default.reportImage = getStringValue(registryKey.GetValue("reportImage"), withEncript: false);
					Settings.Default.Save();
					Settings.Default.Save();
				}
				registryKey.Close();
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
		}
	}
}
