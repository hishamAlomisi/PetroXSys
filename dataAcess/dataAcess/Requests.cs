using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;

namespace dataAcess
{
	public class Requests
	{
		private static string columnsName;

		private static string description;

		private static string docID;

		private static string btnName = "";

		public static DataTable getData(string query)
		{
			return GetDataWithParameters(query);
		}

		public static DataTable GetDataWithParameters(string query, params SqlParameter[] parameters)
		{
			using var timing = Presentation.FormOpeningTiming.Measure("SQL adapter and table fill");
			DataTable dataTable = new DataTable();
			try
			{
				using (var connection = dataAccessLayer.CreateConnection())
				using (var command = BranchDatabase.ReadCommand(query, connection))
				using (var adapter = new SqlDataAdapter(command))
				{
					if (parameters.Length > 0) adapter.SelectCommand.Parameters.AddRange(parameters);
					BranchDatabase.Open(connection);
					adapter.Fill(dataTable);
				}
			}
			catch (Exception ex)
			{
				dataTable = ReadError(ex);
			}
			return dataTable;
		}

		public static async Task<DataTable> ReadOpeningRecordsAsync(string query, CancellationToken token, params SqlParameter[] parameters)
		{
			using var timing = Presentation.FormOpeningTiming.Measure("SQL adapter and table fill (async)");
			try
			{
				using var connection = dataAccessLayer.CreateConnection();
				using var command = BranchDatabase.ReadCommand(query, connection);
				using var adapter = new SqlDataAdapter(command);
				if (parameters.Length > 0) adapter.SelectCommand.Parameters.AddRange(parameters);
				await BranchDatabase.OpenAsync(connection, token).ConfigureAwait(false);
				var table = new DataTable();
				await Task.Run(() =>
				{
					using var cancellation = token.Register(adapter.SelectCommand.Cancel);
					token.ThrowIfCancellationRequested();
					adapter.Fill(table);
				}, token).ConfigureAwait(false);
				return table;
			}
			catch (Exception ex)
			{
				token.ThrowIfCancellationRequested();
				return ReadError(ex);
			}
		}

		private static DataTable ReadError(Exception error)
		{
			var table = new DataTable();
			table.Columns.Add("error");
			table.Rows.Add(error.Message);
			return table;
		}

		public static DataTable getDataWithStoredProcedure(string storage_procedure, SqlParameter[] param)
		{
			DataTable dataTable = new DataTable();
			try
			{
				using var connection = dataAccessLayer.CreateConnection();
				using var sqlCommand = new SqlCommand
				{
					CommandType = CommandType.StoredProcedure,
					CommandText = storage_procedure,
					Connection = connection
				};
				if (param != null)
				{
					sqlCommand.Parameters.AddRange(param);
				}
				BranchDatabase.Open(connection);
				using var adapter = new SqlDataAdapter(sqlCommand);
				adapter.Fill(dataTable);
			}
			catch (Exception ex)
			{
				dataTable.Columns.Add("err");
				dataTable.Columns.Add("err2");
				dataTable.Rows.Add();
				dataTable.Rows[0][0] = ex.Message;
				dataTable.Rows[0][1] = "err";
			}
			finally
			{
			}
			return dataTable;
		}

		public static string SetData(string query)
		{
			string text;
			try
			{
				using var connection = dataAccessLayer.CreateConnection();
				using var dbCommand = BranchDatabase.WriteCommand(query, connection);
				BranchDatabase.Open(connection);
				text = dbCommand.ExecuteNonQuery().ToString();
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			if (text.Length > 3 || (!(text != "-1") && !(text != "0")))
			{
				return text;
			}
			return "ok";
		}

		public static string setDataWithStoredProcedure(string storage_procedure, SqlParameter[] param)
		{
			string text;
			try
			{
				using var connection = dataAccessLayer.CreateConnection();
				using var sqlCommand = new SqlCommand
				{
					CommandType = CommandType.StoredProcedure,
					CommandText = storage_procedure,
					Connection = connection
				};
				if (param != null)
				{
					sqlCommand.Parameters.AddRange(param);
				}
				BranchDatabase.Open(connection);
				text = sqlCommand.ExecuteNonQuery().ToString();
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			if (text.Length > 3 || (!(text != "-1") && !(text != "0")))
			{
				return text;
			}
			return "ok";
		}

		public static string setDataWithTransaction(string Query)
		{
			string text;
			try
			{
				string sql = BranchDatabase.ScopeWrite(Query);
				string cmdText = "declare @result varchar(max), @tran varchar(50)='MyTransaction' BEGIN TRY    BEGIN TRAN @tran     BEGIN TRY      EXECUTE(' " + sql.Replace("'", "''") + "  ');  set @result='ok'  commit TRAN @tran  END TRY  BEGIN CATCH    set @result= ERROR_MESSAGE()   rollback TRAN @tran  END CATCH        END TRY           BEGIN CATCH  IF EXISTS(SELECT [name] FROM sys.dm_tran_active_transactions WHERE name = @tran) begin rollback TRAN @tran end  set @result= ERROR_MESSAGE()   END CATCH IF EXISTS(SELECT [name] FROM sys.dm_tran_active_transactions WHERE name = @tran) begin rollback TRAN @tran end if(@result='ok') begin select @result as result end else begin select @result as result,'' as docID end";
				using var connection = dataAccessLayer.CreateConnection();
				using var dbCommand = new SqlCommand(cmdText, connection);
				BranchDatabase.Open(connection);
				text = dbCommand.ExecuteScalar().ToString();
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			if (text.Length > 2 || (!(text != "-1") && !(text != "0") && !(text.ToLower().Trim() == "ok")))
			{
				return text;
			}
			return "ok";
		}

		public static DataTable setDataWithTransactionWithReturn(string Query, string queryGET)
		{
			DataTable dataTable = new DataTable();
			try
			{
				string sql = BranchDatabase.ScopeWrite(Query);
				string cmdText = "declare @result varchar(max), @tran varchar(50)='MyTransaction' BEGIN TRY       BEGIN TRAN @tran     BEGIN TRY      EXECUTE(' " + sql.Replace("'", "''") + "  ');  set @result='ok'  commit TRAN @tran  END TRY  BEGIN CATCH    set @result= ERROR_MESSAGE()   rollback TRAN @tran  END CATCH        END TRY           BEGIN CATCH  IF EXISTS(SELECT [name] FROM sys.dm_tran_active_transactions WHERE name = @tran) begin rollback TRAN @tran end  set @result= ERROR_MESSAGE()   END CATCH IF EXISTS(SELECT [name] FROM sys.dm_tran_active_transactions WHERE name = @tran) begin rollback TRAN @tran end if(@result='ok') begin select @result as result," + queryGET + " as docID end else begin select @result as result,'' as docID end ";
				using var connection = dataAccessLayer.CreateConnection();
				using var selectCommand = BranchDatabase.ReadCommand(cmdText, connection);
				using var adapter = new SqlDataAdapter(selectCommand);
				BranchDatabase.Open(connection);
				adapter.Fill(dataTable);
				if (dataTable.Columns.Count <= 0)
				{
					dataTable.Columns.Add("result");
					dataTable.Columns.Add("docID");
				}
				if (dataTable.Rows.Count <= 0)
				{
					dataTable.Rows.Add("يوجد خطأ في تنفيذ العملية", "");
				}
			}
			catch (Exception ex)
			{
				dataTable = new DataTable();
				dataTable.Columns.Add("result");
				dataTable.Columns.Add("docID");
				dataTable.Rows.Add(ex.Message + "\n " + ex.StackTrace, "");
			}
			return dataTable;
		}

		public static string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		public static bool deleteWithParam(string tableName, string[] whereColumnsNames, string[] whereColumnsValues, bool infoMsg = true, bool questionMsg = true)
		{
			bool result;
			try
			{
				if (questionMsg && !msg.questionMsg("ستقوم بحذف بيانات السجل المحدد\nهل ترغب بالمتابعة؟", "حذف"))
				{
					result = false;
				}
				else
				{
					string text = "delete from " + tableName;
					new SqlCommand();
					if (whereColumnsNames.Length != 0 || whereColumnsValues.Length != 0)
					{
						if (whereColumnsNames.Length != whereColumnsValues.Length)
						{
							msg.errorMsg("ان عدد القيم المرسلة لاتطابق الشروط");
							return false;
						}
						text += " where ";
						for (int i = 0; i < whereColumnsNames.Length; i++)
						{
							if (whereColumnsNames[i].Contains("@"))
							{
								msg.errorMsg("لايمكنك استخدام علامة @ في استدعاء هذا الامر");
								return false;
							}
							text = ((!double.TryParse(whereColumnsValues[i].Trim('\''), out var _)) ? (text + ((i != 0) ? " and " : "") + whereColumnsNames[i] + "='" + whereColumnsValues[i].Trim('\'') + "'") : (text + ((i != 0) ? " and " : "") + whereColumnsNames[i] + "=" + whereColumnsValues[i].Trim('\'')));
						}
					}
					string text2 = setDataWithTransaction(text);
					if (text2.ToLower() == "ok")
					{
						if (infoMsg)
						{
							msg.infMsg("تمت العملية بنجاح", "حذف");
						}
						result = true;
					}
					else
					{
						msg.errorMsg("خطأ في عملية الحذف\n" + text2, "حذف");
						result = false;
					}
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg("خطأ في عملية الحذف\n" + ex.Message, "حذف");
				result = false;
			}
			return result;
		}

		public static bool insertDataModel(object model, string noRepeatColumnName = "", bool infoMsg = true)
		{
			try
			{
				PropertyInfo[] properties = model.GetType().GetProperties();
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				PropertyInfo[] array = properties;
				foreach (PropertyInfo propertyInfo in array)
				{
					if (propertyInfo.Name == "tableName")
					{
						text3 = propertyInfo.GetValue(model, null)?.ToString();
					}
					else
					{
						if (!(propertyInfo.Name != "id"))
						{
							continue;
						}
						double result;
						bool flag = double.TryParse(propertyInfo.GetValue(model, null)?.ToString(), out result);
						if (flag)
						{
							string text5 = text2;
							text2 = text5 + propertyInfo.GetValue(model, null)?.ToString() + ",";
						}
						else
						{
							string text6 = text2;
							string text7 = "'";
							text2 = text6 + text7 + propertyInfo.GetValue(model, null)?.ToString() + "',";
						}
						text = text + propertyInfo.Name + ",";
						if (noRepeatColumnName.Trim() != string.Empty && propertyInfo.Name.ToLower() == noRepeatColumnName.ToLower())
						{
							string text9;
							if (!flag)
							{
								string text8 = "'";
								text9 = text8 + propertyInfo.GetValue(model, null)?.ToString() + "'";
							}
							else
							{
								text9 = propertyInfo.GetValue(model, null)?.ToString();
							}
							text4 = text9;
						}
					}
				}
				if (text3.Trim() == string.Empty)
				{
					if (infoMsg)
					{
						msg.errorMsg("هذا المودل لايحتوي على خاصية اسم الجدول");
					}
					return false;
				}
				if (noRepeatColumnName.Trim() != string.Empty && getData("select * from " + text3 + " where " + noRepeatColumnName.Trim() + "=" + text4).Rows.Count > 0)
				{
					msg.errorMsg("لايمكنك تكرار هذه القيمة " + text4);
					return false;
				}
				text = text.Trim(',');
				text = "insert into " + text3 + " (" + text + ") values(" + text2.Trim(',') + ");";
				string text10 = setDataWithTransaction(text);
				if (text10.ToLower() == "ok")
				{
					if (infoMsg)
					{
						msg.infMsg("تمت العملية بنجاح", "اضافة");
					}
					return true;
				}
				msg.errorMsg(text10, "اضافة");
				return false;
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message, "اضافة");
				return false;
			}
		}

		public static bool editAllDataModel(object model, string[] whereColumnsNames, string[] whereColumnsValues, string noRepeatColumnName = "", bool infoMsg = true, bool questionMsg = true)
		{
			bool result;
			try
			{
				if (questionMsg && !msg.questionMsg("ستقوم بتعديل بيانات السجل المحدد\nهل ترغب بالمتابعة؟", "تعديل"))
				{
					result = false;
				}
				else
				{
					PropertyInfo[] properties = model.GetType().GetProperties();
					string text = "";
					string text2 = "";
					string text3 = "";
					string text4 = "";
					PropertyInfo[] array = properties;
					foreach (PropertyInfo propertyInfo in array)
					{
						if (propertyInfo.Name == "tableName")
						{
							text2 = propertyInfo.GetValue(model, null)?.ToString();
						}
						else if (propertyInfo.Name != "id")
						{
							text = text + propertyInfo.Name + "=";
							double result2;
							bool flag = double.TryParse(propertyInfo.GetValue(model, null)?.ToString(), out result2);
							if (flag)
							{
								string text5 = text;
								text = text5 + propertyInfo.GetValue(model, null)?.ToString() + ",";
							}
							else
							{
								string text6 = text;
								string text7 = "'";
								text = text6 + text7 + propertyInfo.GetValue(model, null)?.ToString() + "',";
							}
							if (noRepeatColumnName.Trim() != string.Empty && propertyInfo.Name.ToLower() == noRepeatColumnName.ToLower())
							{
								string text9;
								if (!flag)
								{
									string text8 = "'";
									text9 = text8 + propertyInfo.GetValue(model, null)?.ToString() + "'";
								}
								else
								{
									text9 = propertyInfo.GetValue(model, null)?.ToString();
								}
								text3 = text9;
							}
						}
						else if (propertyInfo.Name == "id")
						{
							text4 = propertyInfo.GetValue(model, null)?.ToString();
						}
					}
					if (text2.Trim() == string.Empty)
					{
						msg.errorMsg("هذا المودل لايحتوي على خاصية اسم الجدول");
						result = false;
					}
					else if (noRepeatColumnName.Trim() != string.Empty && getData("select * from " + text2 + " where id!=" + text4 + " and " + noRepeatColumnName.Trim() + "=" + text3).Rows.Count > 0)
					{
						msg.errorMsg("لايمكنك تكرار هذه القيمة " + text3);
						result = false;
					}
					else
					{
						text = "update " + text2 + " set " + text.Trim(',');
						if (whereColumnsNames.Length != 0 || whereColumnsValues.Length != 0)
						{
							if (whereColumnsNames.Length != whereColumnsValues.Length)
							{
								msg.errorMsg("ان عدد القيم المرسلة لاتطابق الشروط");
								return false;
							}
							text += " where ";
							for (int j = 0; j < whereColumnsNames.Length; j++)
							{
								if (whereColumnsNames[j].Contains("@"))
								{
									msg.errorMsg("لايمكنك استخدام علامة @ في استدعاء هذا الامر");
									return false;
								}
								text = ((!double.TryParse(whereColumnsValues[j].Trim('\''), out var _)) ? (text + ((j != 0) ? " and " : "") + whereColumnsNames[j] + "='" + whereColumnsValues[j].Trim('\'') + "'") : (text + ((j != 0) ? " and " : "") + whereColumnsNames[j] + "=" + whereColumnsValues[j].Trim('\'')));
							}
						}
						string text10 = setDataWithTransaction(text);
						if (text10.ToLower() == "ok")
						{
							msg.infMsg("تمت العملية بنجاح", "تعديل");
							result = true;
						}
						else
						{
							msg.errorMsg(text10, "تعديل");
							result = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message, "تعديل");
				result = false;
			}
			return result;
		}

		public static void getColumnsName(object dgv2)
		{
			columnsName = "";
			description = "";
			if (dgv2 is DataGridViewX dataGridViewX)
			{
				columnsName = dataGridViewX.Columns[0].HeaderText.ToString();
				description = dataGridViewX.CurrentRow.Cells[0].Value.ToString();
				for (int i = 1; i < dataGridViewX.Columns.Count; i++)
				{
					columnsName = columnsName + "$" + dataGridViewX.Columns[i].HeaderText.ToString();
					description = description + "$" + dataGridViewX.CurrentRow.Cells[i].Value;
				}
			}
			else if (dgv2 is DataGridView dataGridView)
			{
				columnsName = dataGridView.Columns[0].HeaderText.ToString();
				description = dataGridView.CurrentRow.Cells[0].Value.ToString();
				for (int j = 1; j < dataGridView.Columns.Count; j++)
				{
					columnsName = columnsName + "$" + dataGridView.Columns[j].HeaderText.ToString();
					description = description + "$" + dataGridView.CurrentRow.Cells[j].Value;
				}
			}
		}

		private static string getButtonName(object btn2)
		{
			if (btn2 is ButtonX buttonX)
			{
				return buttonX.Text;
			}
			if (btn2 is Button button)
			{
				return button.Text;
			}
			return "";
		}

		public static string insertAll_intoHistory(string docid, object btn, string doctype, string descriptionNew, object dgv, DateTime thedate, string cellValues = "")
		{
			getColumnsName(dgv);
			btnName = getButtonName(btn);
			return AddHistory(docid, btnName, doctype, columnsName, btnName.Contains("تعديل") ? cellValues : description,
				btnName.Contains("تعديل") ? descriptionNew : "", thedate, clsSettings.userID, BusinessDate.SqlTimestamp(DateTime.Now));
		}

		public static string AddHistory(string docId, string opType, string docType, string columnNames,
			string oldDescription, string newDescription, DateTime date, string userId, string entryTime)
		{
			try
			{
				using var connection = dataAccessLayer.CreateConnection();
				using var command = new SqlCommand(HistorySql, connection);
				command.Parameters.Add("@docId", SqlDbType.BigInt).Value = long.Parse(docId, CultureInfo.InvariantCulture);
				command.Parameters.Add("@action", SqlDbType.VarChar, 50).Value = opType ?? "";
				command.Parameters.Add("@docType", SqlDbType.VarChar, 50).Value = docType ?? "";
				command.Parameters.Add("@cols", SqlDbType.VarChar, 3000).Value = columnNames ?? "";
				command.Parameters.Add("@old", SqlDbType.VarChar, 3000).Value = oldDescription ?? "";
				command.Parameters.Add("@new", SqlDbType.VarChar, 3000).Value = newDescription ?? "";
				command.Parameters.Add("@historyDate", SqlDbType.DateTime).Value = date;
				command.Parameters.Add("@user", SqlDbType.BigInt).Value = long.Parse(userId, CultureInfo.InvariantCulture);
				command.Parameters.Add("@time", SqlDbType.VarChar, 30).Value = entryTime ?? "";
				BranchDatabase.Open(connection);
				command.ExecuteNonQuery();
				return "ok";
			}
			catch (Exception ex) { return ex.Message; }
		}

		internal static string HistorySql => BranchDatabase.IsInstalled
			? "EXEC dbo.PetroXAddHistory @docId,@action,@docType,@cols,@old,@new,@historyDate,@user,@time;"
			: @"INSERT dbo.tblHistory (DocID,OpType,DocType,columnsname,Description,DescriptionNew,TheDate,UserID,EnterTime)
                VALUES (@docId,@action,@docType,@cols,@old,@new,@historyDate,@user,@time);";

		public static bool editDataCustom(string tableName, string[] columnsNames, string[] columnsValues, string[] whereColumnsNames, string[] whereColumnsValues, bool infoMsg = true, bool questionMsg = true)
		{
			bool result;
			try
			{
				if (questionMsg && !msg.questionMsg("ستقوم بتعديل بيانات السجل المحدد\nهل ترغب بالمتابعة؟", "تعديل"))
				{
					result = false;
				}
				else if (tableName.Trim() == string.Empty)
				{
					msg.errorMsg("هذا المودل لايحتوي على خاصية اسم الجدول");
					result = false;
				}
				else
				{
					string text = "update " + tableName + " set ";
					if (columnsNames.Length != 0 || columnsValues.Length != 0)
					{
						if (columnsNames.Length != columnsValues.Length)
						{
							msg.errorMsg("ان عدد القيم المرسلة لاتتطابق في العدد");
							return false;
						}
						for (int i = 0; i < columnsNames.Length; i++)
						{
							if (columnsNames[i].Contains("@"))
							{
								msg.errorMsg("لايمكنك استخدام علامة @ في استدعاء هذا الامر");
								return false;
							}
							text = ((!double.TryParse(columnsValues[i].Trim('\''), out var _)) ? (text + ((i != 0) ? "," : "") + columnsNames[i] + "='" + columnsValues[i].Trim('\'') + "'") : (text + ((i != 0) ? "," : "") + columnsNames[i] + "=" + columnsValues[i].Trim('\'')));
						}
					}
					text = text.Trim(',');
					if (whereColumnsNames.Length != 0 || whereColumnsValues.Length != 0)
					{
						if (whereColumnsNames.Length != whereColumnsValues.Length)
						{
							msg.errorMsg("ان عدد القيم المرسلة لاتطابق الشروط");
							return false;
						}
						text += " where ";
						for (int j = 0; j < whereColumnsNames.Length; j++)
						{
							if (whereColumnsNames[j].Contains("@"))
							{
								msg.errorMsg("لايمكنك استخدام علامة @ في استدعاء هذا الامر");
								return false;
							}
							text = ((!double.TryParse(whereColumnsValues[j].Trim('\''), out var _)) ? (text + ((j != 0) ? " and " : "") + whereColumnsNames[j] + "='" + whereColumnsValues[j].Trim('\'') + "'") : (text + ((j != 0) ? " and " : "") + whereColumnsNames[j] + "=" + whereColumnsValues[j].Trim('\'')));
						}
					}
					string text2 = setDataWithTransaction(text.Trim(','));
					if (text2.ToLower() == "ok")
					{
						msg.infMsg("تمت العملية بنجاح", "تعديل");
						result = true;
					}
					else
					{
						msg.errorMsg(text2, "تعديل");
						result = false;
					}
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message, "تعديل");
				result = false;
			}
			return result;
		}

		public static bool insertDataCustom(string tableName, string[] columnsNames, string[] columnsValues, bool infoMsg = true)
		{
			bool result;
			try
			{
				string text = "";
				string text2 = "";
				if (tableName.Trim() == string.Empty)
				{
					msg.errorMsg("هذا المودل لايحتوي على خاصية اسم الجدول");
					result = false;
				}
				else
				{
					if (columnsNames.Length != 0 || columnsValues.Length != 0)
					{
						if (columnsNames.Length != columnsValues.Length)
						{
							msg.errorMsg("ان عدد القيم المرسلة لاتتطابق في العدد");
							return false;
						}
						for (int i = 0; i < columnsNames.Length; i++)
						{
							if (columnsNames[i].Contains("@"))
							{
								msg.errorMsg("لايمكنك استخدام علامة @ في استدعاء هذا الامر");
								return false;
							}
							text = text + ((i != 0) ? "," : "") + columnsNames[i];
							text2 = ((!double.TryParse(columnsValues[i].Trim('\''), out var _)) ? (text2 + ((i != 0) ? "," : "") + "'" + columnsValues[i].Trim('\'') + "'") : (text2 + ((i != 0) ? "," : "") + columnsValues[i].Trim('\'')));
						}
					}
					string text3 = setDataWithTransaction(("insert into " + tableName + "(" + text.Trim(',') + ") values(" + text2.Trim(',') + ");").Trim(','));
					if (text3.ToLower() == "ok")
					{
						msg.infMsg("تمت العملية بنجاح", "اضافة");
						result = true;
					}
					else
					{
						msg.errorMsg(text3, "اضافة");
						result = false;
					}
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message, "اضافة");
				result = false;
			}
			return result;
		}
	}
}
