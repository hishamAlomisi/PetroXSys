using System;
using System.Management;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Station_System.BL
{
	internal class cls_encryption
	{
		private string newPWD = "";

		private string theName1 = "$$#h$$i$sh$a#m$$f$o#r$$s#of$_t$_$#";

		private string theName2 = "ا$$_$هس#ا#ش$#_ةب#خقس$$خب$#_ف$_#_";

		public string getPWD(string PWD)
		{
			newPWD = "";
			if (PWD != "0")
			{
				HashAlgorithm hashAlgorithm = MD5.Create();
				byte[] bytes = Encoding.ASCII.GetBytes(PWD);
				byte[] array = hashAlgorithm.ComputeHash(bytes);
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.Append("!" + array[i].ToString("x2") + "$");
				}
				newPWD = stringBuilder.ToString().Substring(3, Convert.ToInt32(Math.Floor(Convert.ToDouble(stringBuilder.Length / 2))));
			}
			else
			{
				newPWD = PWD;
			}
			return newPWD;
		}

		public string getCPUID()
		{
			string text = "";
			foreach (ManagementBaseObject instance in new ManagementClass("win32_processor").GetInstances())
			{
				ManagementObject managementObject = (ManagementObject)instance;
				if (!(text != ""))
				{
					text = managementObject.Properties["processorID"].Value.ToString();
					Program.DviceID = text + Dns.GetHostName();
					return text + Dns.GetHostName();
				}
			}
			Program.DviceID = text + Dns.GetHostName();
			return text + Dns.GetHostName();
		}

		public string P_Local1()
		{
			return getPWD(theName1.Replace("$", "").Replace("#", "").Replace("_", "") + DateTime.Now.Date.Year);
		}

		public string P_Local2()
		{
			return getPWD(theName2.Replace("$", "").Replace("#", "").Replace("_", "") + DateTime.Now.Date.Year);
		}
	}
}
