using System.Data;
using System.Data.SqlClient;
using dataAcess;

namespace Station_System.BL
{
	internal class cls_salsePonit_DAL
	{
		private string result;

		public cls_salsePonit_DAL(object dal)
		{
		}

		public string[] ProductsGroup_Params()
		{
			return new string[7] { "ArabicName", "EnglishName", "theCostAccount", "details", "fatherID", "processID", "processType" };
		}

		public string PassData(string[] parameters, string[] param_Names, string storedName)
		{
			SqlParameter[] array = new SqlParameter[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = new SqlParameter("@" + param_Names[i], SqlDbType.VarChar, 700);
				array[i].Value = parameters[i];
			}
			result = Requests.setDataWithStoredProcedure(storedName, array);
			if (!(result.ToLower() == "ok"))
			{
				return result;
			}
			return "1";
		}
	}
}
