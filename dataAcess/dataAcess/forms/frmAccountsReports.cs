using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using dataAcess.Presentation;
using dataAcess.Properties;
using dataAcess.classes;

namespace dataAcess.forms
{
	public partial class frmAccountsReports : BaseForm, IRecordPageHost, IHostedFormPermissionOwner
	{
		private string thedatess = "";

		private string accountIDD = "";

		private string docType = "DECLARE @DocType nvarchar(50) = null;";

		private string currencys = "DECLARE @CurrencyID bigint = null;";

		private DataTable dtLbxAccounts = new DataTable();

		private DataTable dtCurrencies2 = new DataTable();

		private DataTable dtCurrencies1 = new DataTable();

		private DataTable dtAllCurrencies = new DataTable();

		private StatementPrint printedStatement;

		private DataTable dtRows = new DataTable();

		private bool showEradatChecked;

		private DataTable dtAllSelectedAccounts = new DataTable();

		private HashSet<string> selectedAccounts;


		private void BindDocumentTypes(DataTable fundInventoryTypes)
		{
			// Use the values written to tblEntries.DocType, including entries opened from report commands.

			var names = new List<string> {
				"قبض عملاء", "صرف عملاء", "سند قبض متعدد", "سند صرف متعدد", "قيد بسيط", "قيد مزدوج", "رصيد افتتاحي",
				"شراء العملات", "بيع العملات", "شراء عملة", "بيع عملة",
				"عمليات البيع اليومية", "فاتورة مرتجع مبيعات", "فاتورة مشتريات مشتقات",
				"فاتورة مشتريات", "فاتورة توريد مشتقات", "تسوية المخزون",
				"فارق تغيير اسعار البيع", "رصيد افتتاحي مشتقات نفطية"
			};

			// Fund stocktakes are posted by the database's installed sp_AddFundInventory.
			var stocktakeTypes = fundInventoryTypes.Columns.Contains("DocType")
				? fundInventoryTypes.Rows.Cast<DataRow>().Select(row => Convert.ToString(row["DocType"]))
					.Where(name => !string.IsNullOrWhiteSpace(name))
				: Enumerable.Empty<string>();
			names.AddRange(stocktakeTypes.DefaultIfEmpty("جرد الصندوق"));

			var choices = new DataTable();
			choices.Columns.Add("theValue");
			choices.Columns.Add("theText");
			choices.Rows.Add("", "<كافة المستندات>");
			foreach (string name in names.Distinct(StringComparer.Ordinal)) choices.Rows.Add(name, name);
			cmbDoc.DisplayMemberPath = "theText";
			cmbDoc.SelectedValuePath = "theValue";
			cmbDoc.ItemsSource = choices.DefaultView;
			cmbDoc.SelectedIndex = 0;
		}

		private void initalData()
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("theValue");
				dataTable.Columns.Add("theText");
				dataTable.Rows.Add("1", "كشف كافة الحسابات");
				dataTable.Rows.Add("2", "كشف اجمالي كافة الحسابات");
				dataTable.Rows.Add("3", "كشف كافة الحسابات محول الى عملة واحدة");
				cmbRptType1.ItemsSource = dataTable.DefaultView;
				cmbRptType1.DisplayMemberPath = "theText";
				cmbRptType1.SelectedValuePath = "theValue";
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add("theValue");
				dataTable2.Columns.Add("theText");
				dataTable2.Rows.Add("vewMain2.theDate<=", "حتى يوم");
				dataTable2.Rows.Add("vewMain2.theDate=", "خلال يوم");
				dataTable2.Rows.Add("between", "خلال الفترة من");
				dataTable2.Rows.Add("month(vewMain2.theDate)=", "خلال شهر");
				dataTable2.Rows.Add("year(vewMain2.theDate)=", "خلال سنة");
				cmbShowType1.ItemsSource = dataTable2.DefaultView;
				cmbShowType1.DisplayMemberPath = "theText";
				cmbShowType1.SelectedValuePath = "theValue";
				cmbShowType2.ItemsSource = myData.cloneDataTable(dataTable2).DefaultView;
				cmbShowType2.DisplayMemberPath = "theText";
				cmbShowType2.SelectedValuePath = "theValue";
				cmbShowType2.SelectedIndex = 0;
				DataTable dataTable3 = new DataTable();
				dataTable3.Columns.Add("theValue");
				dataTable3.Columns.Add("theText");
				dataTable3.Rows.Add("having SUM(mcAmount)<>0", "الدائنون والمدينون");
				dataTable3.Rows.Add("having sum(mcAmount)>0", "الدائنون فقط");
				dataTable3.Rows.Add("having sum(mcAmount)<0", "المدينون فقط");
				cmbAccountType.ItemsSource = dataTable3.DefaultView;
				cmbAccountType.DisplayMemberPath = "theText";
				cmbAccountType.SelectedValuePath = "theValue";
				BindCurrencyChoices();
				BindDocumentTypes(new DataTable());
				foreach (ComboBox choice in new[] { cmbRptType1, cmbShowType1, cmbShowType2, cmbAccountType, cmbCurrency1, cmbCurrency2 })
					choice.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				msg.infMsg(ex.Message);
			}
		}

		private void BindCurrencyChoices()
		{
			dtCurrencies1 = new DataTable();
			dtCurrencies1.Columns.Add("id");
			dtCurrencies1.Columns.Add("currencyName");
			dtCurrencies1.Columns.Add("exchangePrice");
			dtCurrencies1.Rows.Add("0", "<كافة العملات>", "0");
			dtCurrencies2 = myData.cloneDataTable(dtCurrencies1);
			dtAllCurrencies = dtCurrencies1.Clone();
			foreach (DataRow row in dataClass.dtCurrencies.Rows)
				dtAllCurrencies.Rows.Add(Convert.ToString(row["id"], CultureInfo.InvariantCulture),
					row["currencyName"], Convert.ToString(row["exchangePrice"], CultureInfo.InvariantCulture));
			dtCurrencies1.Merge(myData.cloneDataTable(dtAllCurrencies));
			cmbCurrency1.ItemsSource = dtCurrencies1.DefaultView;
			cmbCurrency1.DisplayMemberPath = "currencyName";
			cmbCurrency1.SelectedValuePath = "id";
			dtCurrencies2.Rows[0]["currencyName"] = " < اجمالي كافة العملات>";
			dtCurrencies2.Rows.Add("20", "<تفصيلي كافة العملات>", "0");
			dtCurrencies2.Merge(myData.cloneDataTable(dtAllCurrencies));
			cmbCurrency2.ItemsSource = dtCurrencies2.DefaultView;
			cmbCurrency2.DisplayMemberPath = "currencyName";
			cmbCurrency2.SelectedValuePath = "id";
		}

		private string getShowType1(string accountFilter, (DateTime? From, DateTime Through) dates)
		{
			string text = accountFilter + DateCondition(dates.From, dates.Through);
			if (cmbCurrency1.SelectedIndex > 0 && cmbRptType1.SelectedIndex != 2)
			{
				text = text + " and currencyID=" + cmbCurrency1.SelectedValue;
			}
			if (chkHideEradat.IsChecked.GetValueOrDefault() && chkHideEradat.IsEnabled)
			{
				text += " and (accountNumber not like '3%' and accountNumber not like '4%')";
			}
			return text;
		}

		private string getEradat(string groupAccount, string showType)
		{
			string result = "";
			if (cmbRptType1.SelectedIndex == 0)
			{
				result = string.Concat("select CASE WHEN SUM(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],currency as[العملة],case when substring(accountNumber,1,1)='3' then N'المصروفات' else case when substring(accountNumber,1,1)='4' then N'الايرادات' else '' end end  as[الحساب],CASE WHEN SUM(mcAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل مدين],\r\n                    CASE WHEN SUM(mcAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل دائن] from vewMain2 where substring(accountNumber,1,1) in('3','4') " + groupAccount + " ", showType, " group by currency,substring(accountNumber,1,1)  ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(amount)<>0")) ? cmbAccountType.SelectedValue : ((chkHideZero.IsChecked.GetValueOrDefault() && chkHideZero.IsEnabled) ? "having SUM(amount)<>0" : ""));
			}
			else if (cmbRptType1.SelectedIndex == 2)
			{
				result = string.Concat("select CASE WHEN SUM(exchangeAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(exchangeAmount)/", dtCurrencies1.Rows[cmbCurrency1.SelectedIndex]["exchangePrice"], ") AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(exchangeAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(exchangeAmount)/", dtCurrencies1.Rows[cmbCurrency1.SelectedIndex]["exchangePrice"], ") AS decimal(38,18)))) ELSE '' END as [دائن],N'", cmbCurrency1.Text.Replace("'", "''"), "' as[العملة],case when substring(accountNumber,1,1)='3' then N'المصروفات' else case when substring(accountNumber,1,1)='4' then N'الايرادات' else '' end end  as[الحساب] from vewMain2 where  substring(accountNumber,1,1) in('3','4')  " + groupAccount + " ", showType, " group by substring(accountNumber,1,1)  ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(amount)<>0")) ? cmbAccountType.SelectedValue : ((chkHideZero.IsChecked.GetValueOrDefault() && chkHideZero.IsEnabled) ? "having SUM(amount)<>0" : ""));
			}
			return result;
		}

		private async Task getAllAccountReport(CancellationToken token)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			try
			{
				var selectedIds = accountTree.CheckedLeaves().Select(id => long.Parse(id, CultureInfo.InvariantCulture))
					.Concat(new[] { 0L }).Distinct().ToArray();
				// Large literal IN lists can exhaust the SQL Server 2008 expression/plan limits.
				bool largeSelection = selectedIds.Length > 256;
				string accountFilter = largeSelection ? " AND accountID IN (SELECT ID FROM #StatementAccounts) "
					: " AND accountID IN (" + string.Join(",", selectedIds.Select(id => id.ToString(CultureInfo.InvariantCulture))) + ") ";
				var dates = StatementDates(cmbShowType1.SelectedIndex, dtp_1.Value, dtpTo_1.Value);
				string showType = getShowType1(accountFilter, dates);
				string groupAccount = await Task.Run(() => initialClass.getGroupAccount("Account", withAnd: true,
					madenType: false, daenType: false, ShowAccounts: true), token);
				token.ThrowIfCancellationRequested();
				string query = "";
				if (cmbRptType1.SelectedIndex == 2 && cmbCurrency1.SelectedIndex == 0)
				{
					msg.warningMsg("يجب تحديد العملة");
					dataAcess.Presentation.NativeInputState.Focus(cmbCurrency1);
					return;
				}
				if (cmbRptType1.SelectedIndex == 0)
				{
					query = string.Concat("select CASE WHEN SUM(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],currency as[العملة],accountName as[الحساب],CASE WHEN SUM(mcAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل مدين],\r\n                    CASE WHEN SUM(mcAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل دائن],NULLIF(accountID,0) AS AccountID from vewMain2 where currencyID<>0 " + groupAccount + " ", showType, (!chkShowEradatDetails.IsChecked.GetValueOrDefault() || !chkShowEradatDetails.IsEnabled) ? " and (accountNumber not like '3%' and accountNumber not like '4%') " : "", " group by currency,accountName,accountID ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(mcAmount)<>0")) ? cmbAccountType.SelectedValue : (chkHideZero.IsChecked.GetValueOrDefault() ? "having SUM(mcAmount)<>0" : ""));
				}
				else if (cmbRptType1.SelectedIndex == 1)
				{
					query = string.Concat("select CASE WHEN SUM(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],currency as[العملة],CASE WHEN SUM(mcAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل مدين],\r\n                    CASE WHEN SUM(mcAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل دائن] from vewMain2 where currencyID<>0 " + groupAccount + " ", showType, " group by currency ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(mcAmount)<>0")) ? cmbAccountType.SelectedValue : (chkHideZero.IsChecked.GetValueOrDefault() ? "having SUM(mcAmount)<>0" : ""));
				}
				else if (cmbRptType1.SelectedIndex == 2)
				{
					query = string.Concat("select CASE WHEN SUM(exchangeAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(exchangeAmount)/", dtCurrencies1.Rows[cmbCurrency1.SelectedIndex]["exchangePrice"], ") AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(exchangeAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(exchangeAmount)/", dtCurrencies1.Rows[cmbCurrency1.SelectedIndex]["exchangePrice"], ") AS decimal(38,18)))) ELSE '' END as [دائن],N'", cmbCurrency1.Text.Replace("'", "''"), "' as[العملة],accountName as[الحساب],NULLIF(accountID,0) AS AccountID from vewMain2 where currencyID<>0 " + groupAccount + " ", showType, (!chkShowEradatDetails.IsChecked.GetValueOrDefault() || !chkShowEradatDetails.IsEnabled) ? " and (accountNumber not like '3%' and accountNumber not like '4%') " : "", " group by accountName,accountID ", (!(cmbAccountType.SelectedValue.ToString() == "having SUM(mcAmount)<>0")) ? cmbAccountType.SelectedValue : (chkHideZero.IsChecked.GetValueOrDefault() ? "having SUM(mcAmount)<>0" : ""));
				}
				string reportSql = query;
				string extraSql = (!chkShowEradatDetails.IsChecked.GetValueOrDefault() || !chkShowEradatDetails.IsEnabled) &&
					cmbRptType1.SelectedIndex != 1 ? getEradat(groupAccount, showType) : null;
				bool hasCurrency = cmbCurrency1.SelectedIndex > 0;
				string currency = cmbCurrency1.Text;
				var heading = CapturePrintHeading(false);
				var dataTable = await Task.Run(async () =>
				{
					string accountXml = largeSelection ? string.Concat(selectedIds.Select(id =>
						"<i>" + id.ToString(CultureInfo.InvariantCulture) + "</i>")) : null;
					Task<DataTable> Read(string sql)
					{
						if (!largeSelection) return ReadReportAsync(sql, token);
						const string setup = @"SELECT n.i.value('(text())[1]','bigint') AS ID INTO #StatementAccounts
FROM @ids.nodes('/i') AS n(i);
CREATE UNIQUE CLUSTERED INDEX IX_StatementAccounts ON #StatementAccounts(ID); ";
						return ReadReportAsync(setup + sql, token, false,
							new System.Data.SqlClient.SqlParameter("@ids", SqlDbType.Xml) { Value = accountXml });
					}
					var table = await Read(reportSql).ConfigureAwait(false);
					if (!string.IsNullOrWhiteSpace(extraSql))
					{
						using var extra = await Read(extraSql).ConfigureAwait(false);
						table.Merge(extra);
					}
					for (int i = table.Rows.Count - 1; i >= 0; i--)
					{
						token.ThrowIfCancellationRequested();
						string debit = table.Rows[i][0].ToString().Trim(), credit = table.Rows[i][1].ToString().Trim();
						if ((debit == "" || debit == "0") && (credit == "" || credit == "0")) table.Rows.RemoveAt(i);
					}
					getTotal(table, hasCurrency, currency);
					return table;
				}, token);
				await PrepareLedgerAsync(dataTable, token);
				token.ThrowIfCancellationRequested();
				printedStatement = heading;
				allAccountsThrough = dates.Through;
				BindLedger(dataTable);
				btnPrintAll1.IsEnabled = btnPrintOne1.IsEnabled = dataTable.Rows.Count > 0;
			}
			catch (Exception ex) when (!token.IsCancellationRequested)
			{
				msg.errorMsg(ex.Message);
			}
		}

		private static (DateTime? From, DateTime Through) StatementDates(int mode, DateTime date, DateTime through)
		{
			date = date.Date;
			switch (mode)
			{
				case 0: return (null, date);
				case 1: return (date, date);
				case 2:
					if (through.Date < date) throw new ArgumentException("تاريخ نهاية الفترة يجب ألا يسبق تاريخ بدايتها.");
					return (date, through.Date);
				case 3: return (new DateTime(date.Year, date.Month, 1), new DateTime(date.Year, date.Month, GetLastDateOfMonth(date)));
				case 4: return (new DateTime(date.Year, 1, 1), new DateTime(date.Year, 12, 31));
				default: throw new ArgumentOutOfRangeException(nameof(mode));
			}
		}

		private static string SqlDate(DateTime date) => "'" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "'";

		private static string DateCondition(DateTime? from, DateTime through)
		{
			return (from.HasValue ? " and vewMain2.theDate >= " + SqlDate(from.Value) : "") +
				" and vewMain2.theDate < DATEADD(day,1," + SqlDate(through) + ") ";
		}

		private string getShowType2()
		{
			accountIDD = lbxAccounts.SelectedValue.ToString();
			string account = " where vewMain2.accountID=" + accountIDD;
			var dates = StatementDates(cmbShowType2.SelectedIndex, dtp_2.Value, dtpTo_2.Value);
			string text = account + DateCondition(dates.From, dates.Through);
			thedatess = "DECLARE @DateFrom date = " + (dates.From.HasValue ? SqlDate(dates.From.Value) : "NULL") +
				"; DECLARE @DateTo date = " + SqlDate(dates.Through) + "; ";
			string selectedDocument = Convert.ToString(cmbDoc.SelectedValue);
			string documentSql = string.IsNullOrEmpty(selectedDocument) ? "NULL" : "N'" + selectedDocument.Replace("'", "''") + "'";
			docType = "DECLARE @DocType nvarchar(50) = " + documentSql + ";";
			if (!string.IsNullOrEmpty(selectedDocument))
			{
				string condition = " and vewMain2.docType=" + documentSql + " ";
				text += condition;
			}
			currencys = "DECLARE @CurrencyID bigint = null;";
			if (cmbCurrency2.SelectedIndex > 1)
			{
				currencys = "DECLARE @CurrencyID bigint = " + cmbCurrency2.SelectedValue?.ToString() + ";";
				text = string.Concat(text, " and vewMain2.currencyID=", cmbCurrency2.SelectedValue, " ");
			}
			return text;
		}

		public static int GetLastDateOfMonth(DateTime date)
		{
			return DateTime.DaysInMonth(date.Year, date.Month);
		}

		// Keep the standalone SQL projection available to consumers that request the full report in SQL.
		public string getStringReport()
		{
			string conformingSource = BranchDatabase.ScopeRead(
				"SELECT ID,AccountID,CurrencyID,EntryID,Balance FROM dbo.tblConforming", filterReferenceSources: false)
				.Replace("'", "''");
			return "\r\nSET NOCOUNT ON;\r\n\r\nSET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON;\r\nSET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET QUOTED_IDENTIFIER ON;\r\nSET NUMERIC_ROUNDABORT OFF;\r\nDECLARE @AccountID bigint = " + accountIDD + ";        \r\n" + currencys + "  \r\n" + thedatess + "\r\nDECLARE @WithoutLastBalance bit = " + (chkWithoutBackAmount.IsChecked.GetValueOrDefault() ? "1" : "0") + ";\r\nDECLARE @ShowBalance bit = " + (chkWithDetials.IsChecked.GetValueOrDefault() ? "1" : "0") + ";            -- 1 أو NULL: حساب وعرض الرصيد وحالته؛ 0: حركات الفترة فقط دون حسابهما\r\n" + docType + "\r\n\r\nDECLARE @ShowInvoiceDetails bit = " + (chkInvoiceDetails.IsChecked.GetValueOrDefault() ? 1 : 0) + ";\r\nDECLARE @UserID bigint = NULL;            -- نفس نطاق المستخدم في شاشة EBS\r\nDECLARE @FiscalYear varchar(50) = NULL;   -- مثل '2026'؛ يطابق TheYear النصي في الفترة فقط\r\nDECLARE @Side tinyint = 0;                -- 0: الكل، 1: مدين، 2: دائن\r\nDECLARE @IncludeConformingNotes bit = 1;\r\nDECLARE @RoundDigits int = 2;             -- مطابق لإعداد EBS؛ NULL: مقارنة المطابقة دون تقريب\r\nDECLARE @DateToExclusive datetime;\r\n-- BEGIN QUERY BODY: التطبيق يمرر المعاملات أعلاه بأسماء وأنواع صريحة.\r\nIF (@DateFrom IS NOT NULL AND @DateTo IS NOT NULL AND @DateFrom > @DateTo)\r\n   OR @DateFrom < CONVERT(date,'17530101') OR @DateTo >= CONVERT(date,'99991231')\r\n   OR (@Side IS NOT NULL AND @Side NOT IN (0,1,2))\r\n   OR (ISNULL(@ShowBalance,1)=1 AND @RoundDigits IS NOT NULL AND @RoundDigits NOT BETWEEN 0 AND 15)\r\nBEGIN\r\n    RAISERROR(N'راجع الفترة والجانب ومعاملات التقريب.',16,1);\r\n    RETURN;\r\nEND;\r\nSET @DateToExclusive = DATEADD(day,1,CONVERT(datetime,@DateTo));\r\n-- مسار الحركات دون الرصيد الجاري: يعرض الرصيد السابق عند طلبه، دون حساب عمود الرصيد أو المطابقة.\r\n-- Format amounts in a separate materialized table to avoid SQL error 8632.\r\nCREATE TABLE #EbsFmt5\r\n(\r\n    Value decimal(38,9) NOT NULL PRIMARY KEY,\r\n    Grouped varchar(60) NULL,\r\n    Decimals varchar(10) NULL,\r\n    DisplayValue varchar(80) NULL\r\n);\r\n-- Stage invoice lines independently so the balance query remains simple (SQL Server 2008 R2).\r\nCREATE TABLE #EbsInvoiceTargets\r\n(\r\n    EntryID bigint NOT NULL PRIMARY KEY,\r\n    InvoiceKind tinyint NOT NULL\r\n);\r\nCREATE TABLE #EbsInvoiceLines\r\n(\r\n    LineOrder bigint NOT NULL,\r\n    EntryID bigint NOT NULL,\r\n    LineText nvarchar(max) NULL, PRIMARY KEY(EntryID,LineOrder)\r\n);\r\nCREATE TABLE #EbsInvoiceDetails\r\n(\r\n    EntryID bigint NOT NULL PRIMARY KEY,\r\n    Details nvarchar(max) NULL\r\n);\r\nDECLARE @CommaPos int;\r\nIF @ShowBalance=0\r\nBEGIN\r\n    SELECT d.AccountID, d.CurrencyID, e.TheDate, e.ID AS EntryID, d.ID AS DetailID,\r\n           v.Amount, CONVERT(nvarchar(150),c.CurrencyName) AS CurrencyName,\r\n           CONVERT(nvarchar(50),e.DocType) AS DocType, e.DocID,\r\n           CONVERT(nvarchar(max),d.Notes) AS Notes\r\n    INTO #EbsMovements\r\n    FROM dbo.tblEntriesDetails d\r\n    JOIN dbo.tblEntries e ON e.ID=d.ParentID\r\n    JOIN dbo.tblAccounts a ON a.ID=d.AccountID\r\n    JOIN dbo.tblCurrencies c ON c.ID=d.CurrencyID\r\n    CROSS APPLY(SELECT CONVERT(decimal(38,9),d.Amount) AS Amount) AS v\r\n    WHERE (@AccountID IS NULL OR d.AccountID=@AccountID)\r\n      AND (@CurrencyID IS NULL OR d.CurrencyID=@CurrencyID)\r\n      AND e.Debited=1\r\n      AND (@DateFrom IS NULL OR e.TheDate>=@DateFrom)\r\n      AND (@DateTo IS NULL OR e.TheDate<@DateToExclusive)\r\n      AND v.Amount<>0\r\n      AND (@DocType IS NULL OR e.DocType=@DocType)\r\n      AND (@UserID IS NULL OR e.UserID=@UserID)\r\n      AND (@FiscalYear IS NULL OR e.TheYear=@FiscalYear)\r\n      AND (@Side IS NULL OR @Side=0 OR (@Side=1 AND v.Amount<0) OR (@Side=2 AND v.Amount>0))\r\n    OPTION(RECOMPILE);\r\n-- الرصيد السابق مستقل عن @ShowBalance ويظهر عند @WithoutLastBalance=0.\r\n-- استخدام نفس نطاق الرصيد السابق في مسار حساب الرصيد؛ لا يتأثر بمرشح @Side.\r\nIF (@WithoutLastBalance IS NULL OR @WithoutLastBalance=0) AND @DateFrom IS NOT NULL\r\nBEGIN\r\n    INSERT #EbsMovements(AccountID,CurrencyID,TheDate,EntryID,DetailID,Amount,CurrencyName,DocType,DocID,Notes)\r\n    SELECT op.AccountID,op.CurrencyID,CONVERT(datetime,'17530101'),CONVERT(bigint,0),CONVERT(bigint,0),\r\n           op.Amount,CONVERT(nvarchar(150),c.CurrencyName),N'',NULL,N'رصيد سابق'\r\n    FROM\r\n    (\r\n        SELECT d.AccountID,d.CurrencyID,SUM(CONVERT(decimal(38,9),d.Amount)) AS Amount\r\n        FROM dbo.tblEntriesDetails d\r\n        JOIN dbo.tblEntries e ON e.ID=d.ParentID\r\n        LEFT JOIN dbo.tblAccounts a ON a.ID=d.AccountID\r\n        LEFT JOIN dbo.tblCurrencies c ON c.ID=d.CurrencyID\r\n        WHERE (@AccountID IS NULL OR d.AccountID=@AccountID)\r\n          AND (@CurrencyID IS NULL OR d.CurrencyID=@CurrencyID)\r\n          AND e.Debited=1 AND e.TheDate<@DateFrom\r\n          AND (@DocType IS NULL OR e.DocType=@DocType)\r\n          AND (@UserID IS NULL OR e.UserID=@UserID)\r\n          AND (@AccountID IS NOT NULL OR a.ID IS NOT NULL)\r\n          AND (@CurrencyID IS NOT NULL OR c.ID IS NOT NULL)\r\n          AND d.Amount IS NOT NULL\r\n        GROUP BY d.AccountID,d.CurrencyID\r\n    ) op\r\n    JOIN dbo.tblCurrencies c ON c.ID=op.CurrencyID\r\n    WHERE op.Amount<>0\r\n      AND (@AccountID IS NULL OR EXISTS(SELECT 1 FROM dbo.tblAccounts WHERE ID=@AccountID))\r\n      AND (@CurrencyID IS NULL OR EXISTS(SELECT 1 FROM dbo.tblCurrencies WHERE ID=@CurrencyID))\r\n    OPTION(RECOMPILE);\r\nEND;\r\n-- إجماليات الحركات الظاهرة لكل عملة (دون خلط العملات).\r\nSELECT CurrencyID,\r\n       CONVERT(decimal(37,9),SUM(CASE WHEN Amount<0 THEN ABS(Amount) ELSE 0 END)) AS TotalDebit,\r\n       CONVERT(decimal(37,9),SUM(CASE WHEN Amount>0 THEN Amount ELSE 0 END)) AS TotalCredit\r\nINTO #EbsCurrencyTotals\r\nFROM #EbsMovements\r\nGROUP BY CurrencyID;\r\nINSERT #EbsFmt5(Value)\r\nSELECT Value FROM\r\n(\r\n    SELECT ABS(Amount) AS Value FROM #EbsMovements\r\n    UNION\r\n    SELECT TotalDebit FROM #EbsCurrencyTotals\r\n    UNION\r\n    SELECT TotalCredit FROM #EbsCurrencyTotals\r\n    UNION\r\n    SELECT ABS(TotalCredit-TotalDebit) FROM #EbsCurrencyTotals\r\n) fmt;\r\n" + FormatStatementAmountsSql() + "\r\nIF ISNULL(@ShowInvoiceDetails,0)=1\r\nBEGIN\r\n    INSERT #EbsInvoiceTargets(EntryID,InvoiceKind)\r\n    SELECT DISTINCT q.EntryID,\r\n           CASE WHEN q.DocType LIKE N'فاتورة مشتريات%' THEN 1\r\n                WHEN q.DocType=N'عمليات البيع اليومية' THEN 2\r\n                WHEN q.DocType=N'فاتورة توريد مشتقات' THEN 3 END\r\n    FROM #EbsMovements AS q\r\n    WHERE q.EntryID IS NOT NULL\r\n      AND (q.DocType LIKE N'فاتورة مشتريات%'\r\n        OR q.DocType=N'عمليات البيع اليومية'\r\n        OR q.DocType=N'فاتورة توريد مشتقات');\r\n    INSERT #EbsInvoiceLines(EntryID,LineOrder,LineText)\r\n" + StatementDetailReader.InvoiceLinesSql("#EbsInvoiceTargets") + ";\r\n    -- FOR XML PATH(TYPE) يحفظ الأحرف مثل & و < داخل أسماء المواد.\r\n    INSERT #EbsInvoiceDetails(EntryID,Details)\r\n    SELECT t.EntryID,\r\n           (SELECT ln.LineText AS [text()]\r\n            FROM #EbsInvoiceLines ln\r\n            WHERE ln.EntryID=t.EntryID\r\n            ORDER BY ln.LineOrder\r\n            FOR XML PATH(''),TYPE).value('.','nvarchar(max)')\r\n    FROM #EbsInvoiceTargets t\r\n    WHERE EXISTS (SELECT 1 FROM #EbsInvoiceLines ln WHERE ln.EntryID=t.EntryID);\r\nEND;\r\n-- تحويل الأعمدة غير النصية إلى نص في المخرجات فقط، لتظهر خلايا الملخص '' وليس NULL.\r\nSELECT CASE WHEN m.Amount<0 THEN f.DisplayValue ELSE '' END AS [مدين],\r\n       CASE WHEN m.Amount>0 THEN f.DisplayValue ELSE '' END AS [دائن],\r\n       m.CurrencyName AS [العملة],m.DocType AS [العملية],\r\n       ISNULL(CONVERT(nvarchar(30),m.DocID),N'') AS [رقمها],\r\n       ISNULL(CONVERT(nvarchar(23),m.TheDate,103),N'') AS [التاريخ],\r\n       ISNULL(CASE WHEN ISNULL(@ShowInvoiceDetails,0)=1 AND inv.EntryID IS NOT NULL\r\n            THEN COALESCE(m.Notes,N'')+COALESCE(inv.Details,N'')\r\n            ELSE m.Notes END,N'') AS [البيان],\r\n       ISNULL(m.CurrencyName,N'') AS [Currency],\r\n       N'0' AS [Conf],\r\n       CASE WHEN m.EntryID=0 AND m.DetailID=0 AND m.TheDate=CONVERT(datetime,'17530101') THEN N'' ELSE ISNULL(CONVERT(nvarchar(30),m.EntryID),N'') END AS [EntryID],\r\n       m.CurrencyID AS SortCurrencyID,CONVERT(tinyint,0) AS SortKind,\r\n       m.AccountID AS SortAccountID,m.TheDate AS SortDate,m.EntryID AS SortEntryID,m.DetailID AS SortDetailID\r\nINTO #EbsDisplayMain\r\nFROM #EbsMovements m\r\nLEFT JOIN #EbsInvoiceDetails inv ON inv.EntryID=m.EntryID\r\nJOIN #EbsFmt5 f ON f.Value=ABS(m.Amount)\r\nOPTION(RECOMPILE);\r\nSELECT [مدين],[دائن],[العملة],[العملية],[رقمها],[التاريخ],[البيان],[Currency],[Conf],[EntryID]\r\nFROM\r\n(\r\n    SELECT [مدين],[دائن],[العملة],[العملية],[رقمها],[التاريخ],[البيان],[Currency],[Conf],[EntryID],\r\n           SortCurrencyID,SortKind,SortAccountID,SortDate,SortEntryID,SortDetailID\r\n    FROM #EbsDisplayMain\r\n    UNION ALL\r\n    SELECT CASE WHEN t.TotalDebit=0 THEN '' ELSE debitFmt.DisplayValue END,\r\n           CASE WHEN t.TotalCredit=0 THEN '' ELSE creditFmt.DisplayValue END,\r\n           N'الاجمالي',N'',N'',N'',N'',ISNULL(CONVERT(nvarchar(150),c.CurrencyName),N''),N'',N'',\r\n           t.CurrencyID,CONVERT(tinyint,1),CONVERT(bigint,0),CONVERT(datetime,'17530101'),CONVERT(bigint,0),CONVERT(bigint,0)\r\n    FROM #EbsCurrencyTotals t\r\n    JOIN #EbsFmt5 debitFmt ON debitFmt.Value=t.TotalDebit\r\n    JOIN #EbsFmt5 creditFmt ON creditFmt.Value=t.TotalCredit\r\n    JOIN dbo.tblCurrencies c ON c.ID=t.CurrencyID\r\n    UNION ALL\r\n    SELECT CASE WHEN t.TotalDebit>t.TotalCredit THEN diffFmt.DisplayValue ELSE '' END,\r\n           CASE WHEN t.TotalCredit>t.TotalDebit THEN diffFmt.DisplayValue ELSE '' END,\r\n           N'الرصيد',N'',N'',N'',N'',ISNULL(CONVERT(nvarchar(150),c.CurrencyName),N''),N'',N'',\r\n           t.CurrencyID,CONVERT(tinyint,2),CONVERT(bigint,0),CONVERT(datetime,'17530101'),CONVERT(bigint,0),CONVERT(bigint,0)\r\n    FROM #EbsCurrencyTotals t\r\n    JOIN #EbsFmt5 diffFmt ON diffFmt.Value=ABS(t.TotalCredit-t.TotalDebit)\r\n    JOIN dbo.tblCurrencies c ON c.ID=t.CurrencyID\r\n) result\r\nORDER BY SortCurrencyID,SortKind,SortAccountID,SortDate,SortEntryID,SortDetailID\r\nOPTION(RECOMPILE);\r\nDROP TABLE #EbsDisplayMain;\r\nDROP TABLE #EbsCurrencyTotals;\r\nDROP TABLE #EbsInvoiceDetails;\r\nDROP TABLE #EbsInvoiceLines;\r\nDROP TABLE #EbsInvoiceTargets;\r\nDROP TABLE #EbsFmt5;\r\nDROP TABLE #EbsMovements;\r\nRETURN;\r\nEND;\r\nDECLARE @RoundPower float = POWER(CONVERT(float,10),ISNULL(@RoundDigits,0));\r\nDECLARE @ScopeExists bit;\r\nSET @ScopeExists=CASE\r\n    WHEN (@AccountID IS NULL OR EXISTS(SELECT 1 FROM dbo.tblAccounts WHERE ID=@AccountID))\r\n     AND (@CurrencyID IS NULL OR EXISTS(SELECT 1 FROM dbo.tblCurrencies WHERE ID=@CurrencyID))\r\n    THEN 1 ELSE 0 END;\r\nCREATE TABLE #EbsStatementRows5\r\n(\r\n    AccountID bigint NOT NULL,CurrencyID bigint NOT NULL,\r\n    RowKind tinyint NOT NULL,DetailID bigint NOT NULL,EntryID bigint NOT NULL,\r\n    TheDate datetime NULL,Amount decimal(38,9) NOT NULL,\r\n    DocType nvarchar(50) COLLATE DATABASE_DEFAULT NULL,DocID bigint NULL,\r\n    Notes nvarchar(max) COLLATE DATABASE_DEFAULT NULL,\r\n    BalanceConforming decimal(38,6) NULL\r\n);\r\nBEGIN TRY\r\nCREATE TABLE #EbsStatementConforming5\r\n(\r\n    AccountID bigint NOT NULL,CurrencyID bigint NOT NULL,EntryID bigint NOT NULL,\r\n    Balance decimal(38,6) NULL\r\n);\r\nIF (@IncludeConformingNotes IS NULL OR @IncludeConformingNotes=1)\r\n   AND OBJECT_ID('dbo.tblConforming','U') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','ID') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','AccountID') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','CurrencyID') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','EntryID') IS NOT NULL\r\n   AND COL_LENGTH('dbo.tblConforming','Balance') IS NOT NULL\r\nBEGIN\r\n    DECLARE @ConformingSql nvarchar(max)=N'\r\n    ;WITH Latest AS\r\n    (\r\n        SELECT AccountID,CurrencyID,EntryID,Balance,\r\n               ROW_NUMBER() OVER(PARTITION BY AccountID,CurrencyID,EntryID ORDER BY ID DESC) AS rn\r\n        FROM (" + conformingSource + ") AS conforming\r\n        WHERE (@AccountID IS NULL OR AccountID=@AccountID)\r\n          AND (@CurrencyID IS NULL OR CurrencyID=@CurrencyID)\r\n          AND AccountID IS NOT NULL AND CurrencyID IS NOT NULL AND EntryID IS NOT NULL\r\n    )\r\n    INSERT #EbsStatementConforming5(AccountID,CurrencyID,EntryID,Balance)\r\n    SELECT AccountID,CurrencyID,EntryID,CONVERT(decimal(38,6),Balance)\r\n    FROM Latest WHERE rn=1\r\n    OPTION(RECOMPILE);';\r\n    EXEC sys.sp_executesql @ConformingSql,N'@AccountID bigint,@CurrencyID bigint',\r\n         @AccountID=@AccountID,@CurrencyID=@CurrencyID;\r\nEND;\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Conforming\r\nON #EbsStatementConforming5(AccountID,CurrencyID,EntryID);\r\n;WITH Opening AS\r\n(\r\n    -- تحويل كل مبلغ قبل SUM يجعل الرصيد السابق يستخدم دقة الحركات نفسها.\r\n    SELECT d.AccountID,d.CurrencyID,SUM(v.Amount) AS Amount\r\n    FROM dbo.tblEntriesDetails AS d\r\n    JOIN dbo.tblEntries AS e ON e.ID = d.ParentID\r\n    CROSS APPLY(SELECT CONVERT(decimal(38,9),d.Amount) AS Amount) AS v\r\n    LEFT JOIN dbo.tblAccounts AS a ON a.ID=d.AccountID\r\n    LEFT JOIN dbo.tblCurrencies AS c ON c.ID=d.CurrencyID\r\n    WHERE (@WithoutLastBalance IS NULL OR @WithoutLastBalance = 0)\r\n      AND @DateFrom IS NOT NULL\r\n      AND (@AccountID IS NULL OR d.AccountID = @AccountID)\r\n      AND (@CurrencyID IS NULL OR d.CurrencyID = @CurrencyID)\r\n      AND e.Debited = 1 AND e.TheDate < @DateFrom\r\n      AND (@DocType IS NULL OR e.DocType = @DocType)\r\n      AND (@UserID IS NULL OR e.UserID = @UserID)\r\n      -- تحفظ وجود الحساب والعملة حتى مع القيود الخارجية غير الموثوقة.\r\n      AND @ScopeExists=1\r\n      AND (@AccountID IS NOT NULL OR a.ID IS NOT NULL)\r\n      AND (@CurrencyID IS NOT NULL OR c.ID IS NOT NULL)\r\n      AND v.Amount IS NOT NULL\r\n    GROUP BY d.AccountID,d.CurrencyID\r\n)\r\nINSERT #EbsStatementRows5\r\n  (AccountID,CurrencyID,RowKind,DetailID,EntryID,TheDate,Amount,DocType,DocID,Notes,BalanceConforming)\r\nSELECT AccountID,CurrencyID,0,0,0,CONVERT(datetime,'17530101'),Amount,'',0,N'رصيد سابق',0\r\nFROM Opening WHERE Amount<>0\r\nUNION ALL\r\nSELECT d.AccountID,d.CurrencyID,1,d.ID,e.ID,e.TheDate,v.Amount,e.DocType,e.DocID,\r\n       CONVERT(nvarchar(max),d.Notes),cf.Balance\r\nFROM dbo.tblEntriesDetails d\r\nJOIN dbo.tblEntries e ON e.ID=d.ParentID\r\nCROSS APPLY(SELECT CONVERT(decimal(38,9),d.Amount) AS Amount) AS v\r\nLEFT JOIN dbo.tblAccounts a ON a.ID=d.AccountID\r\nLEFT JOIN dbo.tblCurrencies c ON c.ID=d.CurrencyID\r\nLEFT JOIN #EbsStatementConforming5 cf ON cf.EntryID=e.ID AND cf.AccountID=d.AccountID AND cf.CurrencyID=d.CurrencyID\r\nWHERE (@AccountID IS NULL OR d.AccountID=@AccountID)\r\n  AND (@CurrencyID IS NULL OR d.CurrencyID=@CurrencyID)\r\n  AND e.Debited=1\r\n  AND (@DateFrom IS NULL OR e.TheDate>=@DateFrom)\r\n  AND (@DateTo IS NULL OR e.TheDate<@DateToExclusive)\r\n  AND v.Amount<>0\r\n  AND (@DocType IS NULL OR e.DocType=@DocType)\r\n  AND (@UserID IS NULL OR e.UserID=@UserID)\r\n  AND (@FiscalYear IS NULL OR e.TheYear=@FiscalYear)\r\n  AND (@Side IS NULL OR @Side=0 OR (@Side=1 AND v.Amount<0) OR (@Side=2 AND v.Amount>0))\r\n  AND @ScopeExists=1\r\n  AND (@AccountID IS NOT NULL OR a.ID IS NOT NULL)\r\n  AND (@CurrencyID IS NOT NULL OR c.ID IS NOT NULL)\r\nOPTION(RECOMPILE);\r\nIF ISNULL(@ShowInvoiceDetails,0)=1\r\nBEGIN\r\n    INSERT #EbsInvoiceTargets(EntryID,InvoiceKind)\r\n    SELECT DISTINCT q.EntryID,\r\n           CASE WHEN q.DocType LIKE N'فاتورة مشتريات%' THEN 1\r\n                WHEN q.DocType=N'عمليات البيع اليومية' THEN 2\r\n                WHEN q.DocType=N'فاتورة توريد مشتقات' THEN 3 END\r\n    FROM #EbsStatementRows5 AS q\r\n    WHERE q.RowKind=1\r\n      AND (q.DocType LIKE N'فاتورة مشتريات%'\r\n        OR q.DocType=N'عمليات البيع اليومية'\r\n        OR q.DocType=N'فاتورة توريد مشتقات');\r\n    INSERT #EbsInvoiceLines(EntryID,LineOrder,LineText)\r\n" + StatementDetailReader.InvoiceLinesSql("#EbsInvoiceTargets") + ";\r\n    -- FOR XML PATH(TYPE) يحفظ الأحرف مثل & و < داخل أسماء المواد.\r\n    INSERT #EbsInvoiceDetails(EntryID,Details)\r\n    SELECT t.EntryID,\r\n           (SELECT ln.LineText AS [text()]\r\n            FROM #EbsInvoiceLines ln\r\n            WHERE ln.EntryID=t.EntryID\r\n            ORDER BY ln.LineOrder\r\n            FOR XML PATH(''),TYPE).value('.','nvarchar(max)')\r\n    FROM #EbsInvoiceTargets t\r\n    WHERE EXISTS (SELECT 1 FROM #EbsInvoiceLines ln WHERE ln.EntryID=t.EntryID);\r\nEND;\r\nDECLARE @BlockSize bigint = 32;\r\n;WITH Ordered AS\r\n(\r\n    SELECT ROW_NUMBER() OVER(PARTITION BY AccountID,CurrencyID ORDER BY RowKind,TheDate,EntryID,DetailID) AS RowNo,\r\n           DENSE_RANK() OVER(ORDER BY AccountID,CurrencyID) AS GroupNo,\r\n           AccountID,CurrencyID,\r\n           RowKind,DetailID,EntryID,TheDate,Amount,BalanceConforming,\r\n           CONVERT(decimal(38,0),ROUND(Amount,0,1))*CONVERT(decimal(10,0),1000000000)\r\n           + CONVERT(decimal(38,0),(Amount % 1)*1000000000) AS AmountUnits\r\n    FROM #EbsStatementRows5\r\n)\r\nSELECT AccountID,CurrencyID,GroupNo,RowNo,(RowNo-1)/@BlockSize AS BlockNo,\r\n       RowKind,DetailID,EntryID,TheDate,Amount,BalanceConforming,AmountUnits\r\nINTO #EbsStatementNumbers\r\nFROM Ordered\r\nOPTION(RECOMPILE,MAXDOP 1);\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Number\r\nON #EbsStatementNumbers(GroupNo,RowNo) WITH(MAXDOP=1);\r\nCREATE NONCLUSTERED INDEX IX_EbsStatement_Block\r\nON #EbsStatementNumbers(GroupNo,BlockNo,RowNo) INCLUDE(AmountUnits) WITH(MAXDOP=1);\r\n-- فهرس منفصل يربط البيان بعد الحساب؛ لا يدخل نص البيان في فرز الرصيد.\r\nCREATE UNIQUE NONCLUSTERED INDEX IX_EbsStatement_Display\r\nON #EbsStatementRows5(AccountID,CurrencyID,RowKind,EntryID,DetailID) WITH(MAXDOP=1);\r\nSELECT GroupNo,BlockNo,SUM(AmountUnits) AS TotalUnits\r\nINTO #EbsStatementBlocks\r\nFROM #EbsStatementNumbers\r\nGROUP BY GroupNo,BlockNo\r\nOPTION(MAXDOP 1);\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_BlockTotal\r\nON #EbsStatementBlocks(GroupNo,BlockNo) WITH(MAXDOP=1);\r\n;WITH BlockCarry AS\r\n(\r\n    SELECT GroupNo,BlockNo,TotalUnits,CONVERT(decimal(38,0),0) AS PriorUnits\r\n    FROM #EbsStatementBlocks WHERE BlockNo=0\r\n    UNION ALL\r\n    SELECT b.GroupNo,b.BlockNo,b.TotalUnits,c.PriorUnits+c.TotalUnits\r\n    FROM BlockCarry c\r\n    JOIN #EbsStatementBlocks b ON b.GroupNo=c.GroupNo AND b.BlockNo=c.BlockNo+1\r\n)\r\nSELECT GroupNo,BlockNo,PriorUnits INTO #EbsStatementCarry\r\nFROM BlockCarry\r\nOPTION(MAXRECURSION 0,MAXDOP 1);\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Carry\r\nON #EbsStatementCarry(GroupNo,BlockNo) WITH(MAXDOP=1);\r\n-- أقصى عدد صفوف في هذا الجمع 32 لكل حركة، مهما كبر حجم الكشف.\r\nSELECT n.GroupNo,n.RowNo,n.BlockNo,x.WithinUnits\r\nINTO #EbsStatementWithin\r\nFROM #EbsStatementNumbers n\r\nCROSS APPLY\r\n(\r\n    SELECT SUM(b.AmountUnits) AS WithinUnits\r\n    FROM\r\n    (\r\n        SELECT TOP(@BlockSize) p.AmountUnits\r\n        FROM #EbsStatementNumbers p\r\n        WHERE p.GroupNo=n.GroupNo AND p.BlockNo=n.BlockNo AND p.RowNo<=n.RowNo\r\n        ORDER BY p.RowNo DESC\r\n    ) b\r\n) x\r\nOPTION(RECOMPILE,MAXDOP 1);\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Within\r\nON #EbsStatementWithin(GroupNo,RowNo) WITH(MAXDOP=1);\r\n-- اسم كل عملة يجلب مرة، ثم يعرض قبل التاريخ حتى عند تحديد مرشح العملة.\r\nSELECT n.CurrencyID,c.CurrencyName\r\nINTO #EbsStatementCurrencies\r\nFROM (SELECT CurrencyID FROM #EbsStatementNumbers GROUP BY CurrencyID) n\r\nJOIN dbo.tblCurrencies c ON c.ID=n.CurrencyID;\r\nCREATE UNIQUE CLUSTERED INDEX IX_EbsStatement_Currency ON #EbsStatementCurrencies(CurrencyID);\r\n;WITH Running AS\r\n(\r\n    SELECT n.*,nx.EntryID AS NextEntryID,\r\n           CONVERT(decimal(38,9), CASE WHEN u.Units<0 THEN '-' ELSE '' END\r\n           + CASE WHEN LEN(d.Digits)>9 THEN LEFT(d.Digits,LEN(d.Digits)-9) ELSE '0' END\r\n           + '.' + RIGHT('000000000'+d.Digits,9)) AS SignedBalance\r\n    FROM #EbsStatementNumbers n\r\n    JOIN #EbsStatementWithin w ON w.GroupNo=n.GroupNo AND w.RowNo=n.RowNo\r\n    JOIN #EbsStatementCarry c ON c.GroupNo=n.GroupNo AND c.BlockNo=n.BlockNo\r\n    CROSS APPLY(SELECT c.PriorUnits+w.WithinUnits AS Units) u\r\n    CROSS APPLY(SELECT CONVERT(varchar(40),ABS(u.Units)) AS Digits) d\r\n    LEFT JOIN #EbsStatementNumbers nx ON nx.GroupNo=n.GroupNo AND nx.RowNo=n.RowNo+1\r\n)\r\nSELECT * INTO #EbsRunning FROM Running OPTION(RECOMPILE,MAXDOP 1);\r\n-- إجماليات السجلات الظاهرة للعملة، بما فيها سطر الرصيد السابق إذا ظهر.\r\nSELECT CurrencyID,\r\n       CONVERT(decimal(37,9),SUM(CASE WHEN Amount<0 THEN ABS(Amount) ELSE 0 END)) AS TotalDebit,\r\n       CONVERT(decimal(37,9),SUM(CASE WHEN Amount>0 THEN Amount ELSE 0 END)) AS TotalCredit\r\nINTO #EbsCurrencyTotalsBalance\r\nFROM #EbsRunning\r\nGROUP BY CurrencyID;\r\nINSERT #EbsFmt5(Value)\r\nSELECT Value FROM\r\n(\r\n    SELECT ABS(Amount) AS Value FROM #EbsRunning\r\n    UNION\r\n    SELECT ABS(SignedBalance) FROM #EbsRunning\r\n    UNION\r\n    SELECT TotalDebit FROM #EbsCurrencyTotalsBalance\r\n    UNION\r\n    SELECT TotalCredit FROM #EbsCurrencyTotalsBalance\r\n    UNION\r\n    SELECT ABS(TotalCredit-TotalDebit) FROM #EbsCurrencyTotalsBalance\r\n) x;\r\n" + FormatStatementAmountsSql() + "\r\nSELECT\r\n    r.CurrencyID AS SortCurrencyID, CONVERT(tinyint,0) AS SortKind, r.AccountID AS SortAccountID, r.RowNo AS SortRowNo,\r\n    CASE WHEN r.Amount<0 THEN fa.DisplayValue ELSE '' END AS [مدين],\r\n    CASE WHEN r.Amount>0 THEN fa.DisplayValue ELSE '' END AS [دائن],\r\n    CASE WHEN r.SignedBalance=0 THEN '' ELSE fb.DisplayValue END AS [الرصيد],\r\n    CASE WHEN r.SignedBalance>0 THEN N'له' WHEN r.SignedBalance<0 THEN N'عليه' ELSE N'صفر' END AS [حالته],\r\n    CONVERT(nvarchar(150),cx.CurrencyName) AS [العملة],\r\n    ISNULL(s.DocType,N'') AS [العملية],ISNULL(CONVERT(nvarchar(30),s.DocID),N'') AS [رقمها],\r\n    CASE WHEN r.RowKind=1 THEN ISNULL(CONVERT(nvarchar(23),r.TheDate,103),N'') ELSE N'' END AS [التاريخ],\r\n    ISNULL(CASE WHEN r.RowKind=0 THEN CONVERT(nvarchar(max),N'رصيد سابق')\r\n      WHEN cf.Balance IS NULL THEN\r\n        CASE WHEN ISNULL(@ShowInvoiceDetails,0)=1 AND inv.EntryID IS NOT NULL\r\n             THEN COALESCE(s.Notes,N'') ELSE s.Notes END\r\n      WHEN (@RoundDigits IS NULL AND cf.Balance=ABS(r.SignedBalance))\r\n        OR (@RoundDigits IS NOT NULL AND rounded.ConformingValue=rounded.StatementValue)\r\n        THEN N'الرصيد مطابق/'+COALESCE(s.Notes,N'')\r\n      ELSE N'خطأ في الرصيد المطابق/'+COALESCE(s.Notes,N'') END\r\n      + CASE WHEN ISNULL(@ShowInvoiceDetails,0)=1 THEN COALESCE(inv.Details,N'') ELSE N'' END,N'') AS [البيان],\r\n    ISNULL(CONVERT(nvarchar(150),cx.CurrencyName),N'') AS [Currency],\r\n    -- 0: لا توجد مطابقة لهذا السجل، 1: خطأ، 2: مطابق.\r\n    -- ت\u064fفحص المطابقة في آخر سطر تفصيلي للقيد وفق منطق البيان الأصلي.\r\n    CONVERT(nvarchar(1),\r\n      CASE WHEN cf.Balance IS NULL THEN 0\r\n           WHEN (@RoundDigits IS NULL AND cf.Balance=ABS(r.SignedBalance))\r\n             OR (@RoundDigits IS NOT NULL AND rounded.ConformingValue=rounded.StatementValue)\r\n           THEN 2 ELSE 1 END) AS [Conf],\r\n    CASE WHEN r.RowKind=1 THEN CONVERT(nvarchar(30),r.EntryID) ELSE N'' END AS [EntryID]\r\nINTO #EbsDisplayBalance\r\nFROM #EbsRunning r\r\nLEFT JOIN #EbsInvoiceDetails inv ON inv.EntryID=r.EntryID AND r.RowKind=1\r\nJOIN #EbsFmt5 fa ON fa.Value=ABS(r.Amount)\r\nJOIN #EbsFmt5 fb ON fb.Value=ABS(r.SignedBalance)\r\nJOIN #EbsStatementRows5 s ON s.AccountID=r.AccountID AND s.CurrencyID=r.CurrencyID AND s.RowKind=r.RowKind\r\n                       AND s.EntryID=r.EntryID AND s.DetailID=r.DetailID\r\nJOIN #EbsStatementCurrencies cx ON cx.CurrencyID=r.CurrencyID\r\nCROSS APPLY\r\n(\r\n    SELECT CASE WHEN r.RowKind=1\r\n       AND (r.NextEntryID<>r.EntryID OR (r.NextEntryID IS NULL AND r.RowNo>1))\r\n       THEN r.BalanceConforming END AS Balance\r\n) cf\r\nCROSS APPLY (SELECT CONVERT(float,cf.Balance) AS c,\r\n                    CONVERT(float,ABS(r.SignedBalance)) AS b) AS fv\r\nCROSS APPLY (SELECT ABS(fv.c)*@RoundPower AS c,\r\n                    fv.b*@RoundPower AS b) AS scaled\r\nCROSS APPLY (SELECT FLOOR(scaled.c) AS c,FLOOR(scaled.b) AS b) AS whole\r\nCROSS APPLY\r\n(\r\n    SELECT\r\n      CASE WHEN ABS(fv.c) >= 1.0E16 THEN fv.c ELSE SIGN(fv.c) *\r\n        (whole.c + CASE WHEN scaled.c-whole.c > 0.5E0\r\n            OR (scaled.c-whole.c = 0.5E0 AND whole.c-2.0E0*FLOOR(whole.c/2.0E0) = 1.0E0)\r\n            THEN 1.0E0 ELSE 0.0E0 END)/@RoundPower END AS ConformingValue,\r\n      CASE WHEN fv.b >= 1.0E16 THEN fv.b ELSE\r\n        (whole.b + CASE WHEN scaled.b-whole.b > 0.5E0\r\n            OR (scaled.b-whole.b = 0.5E0 AND whole.b-2.0E0*FLOOR(whole.b/2.0E0) = 1.0E0)\r\n            THEN 1.0E0 ELSE 0.0E0 END)/@RoundPower END AS StatementValue\r\n) AS rounded\r\nOPTION(RECOMPILE,MAXDOP 1);\r\nSELECT [مدين],[دائن],[الرصيد],[حالته],[العملة],[العملية],[رقمها],[التاريخ],[البيان],[Currency],[Conf],[EntryID]\r\nFROM\r\n(\r\n    SELECT [مدين],[دائن],[الرصيد],[حالته],[العملة],[العملية],[رقمها],[التاريخ],[البيان],[Currency],[Conf],[EntryID],\r\n           SortCurrencyID,SortKind,SortAccountID,SortRowNo\r\n    FROM #EbsDisplayBalance\r\n    UNION ALL\r\n    SELECT CASE WHEN t.TotalDebit=0 THEN '' ELSE debitFmt.DisplayValue END,\r\n           CASE WHEN t.TotalCredit=0 THEN '' ELSE creditFmt.DisplayValue END,\r\n           N'الاجمالي',N'',N'',N'',N'',N'',N'',ISNULL(CONVERT(nvarchar(150),cx.CurrencyName),N''),N'',N'',\r\n           t.CurrencyID,CONVERT(tinyint,1),CONVERT(bigint,0),CONVERT(bigint,0)\r\n    FROM #EbsCurrencyTotalsBalance t\r\n    JOIN #EbsFmt5 debitFmt ON debitFmt.Value=t.TotalDebit\r\n    JOIN #EbsFmt5 creditFmt ON creditFmt.Value=t.TotalCredit\r\n    JOIN #EbsStatementCurrencies cx ON cx.CurrencyID=t.CurrencyID\r\n    UNION ALL\r\n    SELECT CASE WHEN t.TotalDebit>t.TotalCredit THEN diffFmt.DisplayValue ELSE '' END,\r\n           CASE WHEN t.TotalCredit>t.TotalDebit THEN diffFmt.DisplayValue ELSE '' END,\r\n           N'الرصيد',CASE WHEN t.TotalCredit>t.TotalDebit THEN N'له' WHEN t.TotalDebit>t.TotalCredit THEN N'عليه' ELSE N'صفر' END,\r\n           N'',N'',N'',N'',N'',ISNULL(CONVERT(nvarchar(150),cx.CurrencyName),N''),N'',N'',\r\n           t.CurrencyID,CONVERT(tinyint,2),CONVERT(bigint,0),CONVERT(bigint,0)\r\n    FROM #EbsCurrencyTotalsBalance t\r\n    JOIN #EbsFmt5 diffFmt ON diffFmt.Value=ABS(t.TotalCredit-t.TotalDebit)\r\n    JOIN #EbsStatementCurrencies cx ON cx.CurrencyID=t.CurrencyID\r\n) result\r\nORDER BY SortCurrencyID,SortKind,SortAccountID,SortRowNo\r\nOPTION(RECOMPILE,MAXDOP 1);\r\nDROP TABLE #EbsDisplayBalance;\r\nDROP TABLE #EbsCurrencyTotalsBalance;\r\nDROP TABLE #EbsInvoiceDetails;\r\nDROP TABLE #EbsInvoiceLines;\r\nDROP TABLE #EbsInvoiceTargets;\r\nDROP TABLE #EbsFmt5;\r\nDROP TABLE #EbsRunning;\r\nDROP TABLE #EbsStatementRows5;\r\nDROP TABLE #EbsStatementConforming5;\r\nDROP TABLE #EbsStatementNumbers;\r\nDROP TABLE #EbsStatementBlocks;\r\nDROP TABLE #EbsStatementCarry;\r\nDROP TABLE #EbsStatementWithin;\r\nDROP TABLE #EbsStatementCurrencies;\r\nEND TRY\r\nBEGIN CATCH\r\n    IF OBJECT_ID('tempdb..#EbsInvoiceDetails') IS NOT NULL DROP TABLE #EbsInvoiceDetails;\r\n    IF OBJECT_ID('tempdb..#EbsInvoiceLines') IS NOT NULL DROP TABLE #EbsInvoiceLines;\r\n    IF OBJECT_ID('tempdb..#EbsInvoiceTargets') IS NOT NULL DROP TABLE #EbsInvoiceTargets;\r\n    IF OBJECT_ID('tempdb..#EbsDisplayBalance') IS NOT NULL DROP TABLE #EbsDisplayBalance;\r\n    IF OBJECT_ID('tempdb..#EbsCurrencyTotalsBalance') IS NOT NULL DROP TABLE #EbsCurrencyTotalsBalance;\r\n    IF OBJECT_ID('tempdb..#EbsFmt5') IS NOT NULL DROP TABLE #EbsFmt5;\r\n    IF OBJECT_ID('tempdb..#EbsRunning') IS NOT NULL DROP TABLE #EbsRunning;\r\n    IF OBJECT_ID('tempdb..#EbsStatementRows5') IS NOT NULL DROP TABLE #EbsStatementRows5;\r\n    IF OBJECT_ID('tempdb..#EbsStatementConforming5') IS NOT NULL DROP TABLE #EbsStatementConforming5;\r\n    IF OBJECT_ID('tempdb..#EbsStatementNumbers') IS NOT NULL DROP TABLE #EbsStatementNumbers;\r\n    IF OBJECT_ID('tempdb..#EbsStatementBlocks') IS NOT NULL DROP TABLE #EbsStatementBlocks;\r\n    IF OBJECT_ID('tempdb..#EbsStatementCarry') IS NOT NULL DROP TABLE #EbsStatementCarry;\r\n    IF OBJECT_ID('tempdb..#EbsStatementWithin') IS NOT NULL DROP TABLE #EbsStatementWithin;\r\n    IF OBJECT_ID('tempdb..#EbsStatementCurrencies') IS NOT NULL DROP TABLE #EbsStatementCurrencies;\r\n    DECLARE @ErrorText nvarchar(2048),@ErrorNumber int,@ErrorLine int;\r\n    SELECT @ErrorText=ERROR_MESSAGE(),@ErrorNumber=ERROR_NUMBER(),@ErrorLine=ERROR_LINE();\r\n    RAISERROR(N'%s (SQL error %d, line %d)',16,1,@ErrorText,@ErrorNumber,@ErrorLine);\r\n    RETURN;\r\nEND CATCH;\r\n\r\n\r\n\r\n";
		}

		private static string FormatStatementAmountsSql()
		{
			string scale = DisplayNumbers.Places.ToString(CultureInfo.InvariantCulture);
			return @"
UPDATE f SET DisplayValue=" + StatementDetailReader.SqlNumberText("v.Amount") + @"
FROM #EbsFmt5 f CROSS APPLY(SELECT CONVERT(decimal(38," + scale + @"),f.Value) AS Amount) v;
UPDATE #EbsFmt5
SET Grouped=REVERSE(LEFT(DisplayValue,CHARINDEX('.',DisplayValue+'.')-1)),
    Decimals=SUBSTRING(DisplayValue,CHARINDEX('.',DisplayValue+'.'),10);
SET @CommaPos=4;
WHILE @CommaPos<=44
BEGIN
    UPDATE #EbsFmt5 SET Grouped=STUFF(Grouped,@CommaPos,0,',') WHERE LEN(Grouped)>=@CommaPos;
    SET @CommaPos=@CommaPos+4;
END;
UPDATE #EbsFmt5 SET DisplayValue=CASE WHEN Value=0 THEN '' ELSE REVERSE(Grouped)+Decimals END;";
		}

		private static void MarkStatementSummaries(DataTable table)
		{
			if (!table.Columns.Contains("البيان")) return;
			bool hasEntry = table.Columns.Contains("EntryID");
			foreach (DataRow row in table.Rows)
			{
				// The statement projection gives only real documents a date and entry number.
				bool noDate = table.Columns.Contains("التاريخ") && string.IsNullOrWhiteSpace(Convert.ToString(row["التاريخ"]));
				bool noEntry = hasEntry && string.IsNullOrWhiteSpace(Convert.ToString(row["EntryID"]));
				if (noDate && (noEntry || Convert.ToString(row["البيان"]).Trim() == "رصيد سابق"))
					dataAcess.Presentation.GridSummaryRows.Mark(row);
			}
		}

		private static void gettotalColors(DataTable dtRows)
		{
			if (!dtRows.Columns.Contains("Conf")) return;
			string summaryColumn = dtRows.Columns.Contains("الرصيد") ? "الرصيد" : "العملة";
			if (!dtRows.Columns.Contains(summaryColumn)) return;
			foreach (DataRow row in dtRows.Rows)
			{
				string kind = Convert.ToString(row[summaryColumn]);
				if (kind != "الرصيد" && kind != "الاجمالي") continue;
				GridSummaryRows.Mark(row);
				row["Conf"] = -1;
				if (kind != "الرصيد" || !dtRows.Columns.Contains("البيان")) continue;
				string debit = Convert.ToString(row["مدين"], CultureInfo.InvariantCulture).Trim();
				string credit = Convert.ToString(row["دائن"], CultureInfo.InvariantCulture).Trim();
				string amount = debit.Length > 0 ? debit : credit;
				if (amount.Length == 0) continue;
				AmountInWords.TryDescribe(DisplayNumbers.RoundForDisplay(DisplayNumbers.ReadAmount(amount, CultureInfo.InvariantCulture)),
					Convert.ToString(row["Currency"]), out string words, out _);
				row["البيان"] = (debit.Length > 0 ? "الرصيد عليكم " : "الرصيد لكم ") + words;
			}
		}

		private async Task getOneAccountReport(CancellationToken token)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			long account = Convert.ToInt64(lbxAccounts.SelectedValue, CultureInfo.InvariantCulture);
			bool suspended;
			try { suspended = await SuspendedAccounts.IsSuspendedAsync(account, token); }
			catch (InvalidOperationException)
			{
				if (!token.IsCancellationRequested) BindLedger(null);
				throw;
			}
			token.ThrowIfCancellationRequested();
			if (suspended || !await Task.Run(() => AccountVisibility.IsVisible(account, AccountVisibility.Report), token))
			{
				token.ThrowIfCancellationRequested();
				BindLedger(null);
				msg.errorMsg(suspended ? SuspendedAccounts.Message : "ليس لديك صلاحية عرض هذا الحساب.");
				return;
			}
			token.ThrowIfCancellationRequested();
			string where = getShowType2();
			Func<CancellationToken, Task<DataTable>> read;
			if (cmbCurrency2.SelectedIndex == 0)
			{
				string sql = "select CASE WHEN SUM(amount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [مدين],\r\n                    CASE WHEN SUM(amount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(amount)) AS decimal(38,18)))) ELSE '' END as [دائن],currency as[العملة],CASE WHEN SUM(mcAmount) < 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل مدين],\r\n                    CASE WHEN SUM(mcAmount) > 0 THEN CONVERT(varchar(64), (CAST(abs(SUM(mcAmount)) AS decimal(38,18)))) ELSE '' END as [المقابل دائن] from vewMain2 " + where + "  group by currency having SUM(amount)<>0";
				read = ct => ReadReportAsync(sql, ct);
			}
			else
			{
				var dates = StatementDates(cmbShowType2.SelectedIndex, dtp_2.Value, dtpTo_2.Value);
				var detail = new StatementDetailReader(account,
					cmbCurrency2.SelectedIndex > 1 ? (long?)Convert.ToInt64(cmbCurrency2.SelectedValue, CultureInfo.InvariantCulture) : null,
					Convert.ToString(cmbDoc.SelectedValue), dates.From, dates.Through, chkWithoutBackAmount.IsChecked != true,
					chkWithDetials.IsChecked == true, chkInvoiceDetails.IsChecked == true);
				read = detail.ReadAsync;
			}
			await BindSingleStatementAsync(read, token);
		}

		private async Task BindSingleStatementAsync(Func<CancellationToken, Task<DataTable>> read, CancellationToken token)
		{
			var currencies = dtAllCurrencies;
			var heading = CapturePrintHeading(true);
			var table = await Task.Run(async () =>
			{
				var result = await read(token).ConfigureAwait(false);
				MarkStatementSummaries(result);
				if (result.Columns.Contains("Conf")) gettotalColors(result);
				else getOneAccountTotal(result, currencies);
				return result;
			}, token);
			await PrepareLedgerAsync(table, token);
			token.ThrowIfCancellationRequested();
			dtRows = table;
			printedStatement = heading;
			BindLedger(table);
			btnPrintAll2.IsEnabled = table.Rows.Count > 0;
		}

		private static void getTotal(DataTable table, bool hasCurrency, string currency)
		{
			bool hasEquivalent = table.Columns.Contains("المقابل مدين");
			if (table.Rows.Count == 0 || !hasCurrency && !hasEquivalent) return;

			var total = table.NewRow();
			var balance = table.NewRow();
			string label = table.Columns.Contains("الحساب") ? "الحساب" : "العملة";
			if (hasCurrency)
			{
				total["العملة"] = balance["العملة"] = currency;
				SumPair("مدين", "دائن");
			}
			if (hasEquivalent) SumPair("المقابل مدين", "المقابل دائن");
			total[label] = "الاجمالي";
			balance[label] = "الرصيد";
			table.Rows.Add(GridSummaryRows.Mark(total));
			table.Rows.Add(GridSummaryRows.Mark(balance));

			void SumPair(string debitField, string creditField)
			{
				decimal Sum(string column) => table.AsEnumerable()
					.Where(row => !string.IsNullOrWhiteSpace(Convert.ToString(row[column])))
					.Sum(row => DisplayNumbers.ReadAmount(row[column], CultureInfo.InvariantCulture));
				decimal debit = Sum(debitField), credit = Sum(creditField);
				total[debitField] = DisplayNumbers.Format(debit);
				total[creditField] = DisplayNumbers.Format(credit);
				balance[debitField] = DisplayNumbers.Format(Math.Max(debit - credit, 0m));
				balance[creditField] = DisplayNumbers.Format(Math.Max(credit - debit, 0m));
			}
		}

		private static void getOneAccountTotal(DataTable dtRows, DataTable dtAllCurrencies)
		{
			if (dtRows.Rows.Count <= 0)
			{
				return;
			}
			if (dtRows.Columns.Contains("البيان"))
			{
				int i;
				for (i = 0; i < dtAllCurrencies.Rows.Count; i++)
				{
					if (dtRows.Select("[العملة]='" + dtAllCurrencies.Rows[i]["currencyName"].ToString() + "'").Length == 0)
					{
						continue;
					}
					double num = (from DataRow row in dtRows.Rows
						where row["مدين"].ToString() != "" && row["مدين"] != null && row["العملة"] != null && row["العملة"].ToString().Trim() == dtAllCurrencies.Rows[i]["currencyName"].ToString()
						select dataTypes.getDouble(row["مدين"].ToString())).Sum();
					double num2 = (from DataRow row in dtRows.Rows
						where row["دائن"].ToString() != "" && row["دائن"] != null && row["العملة"] != null && row["العملة"].ToString().Trim() == dtAllCurrencies.Rows[i]["currencyName"].ToString()
						select dataTypes.getDouble(row["دائن"].ToString())).Sum();
					int num3 = dtRows.Rows.IndexOf((from DataRow row in dtRows.Rows
						where row["العملة"] != null && row["العملة"].ToString().Trim() == dtAllCurrencies.Rows[i]["currencyName"].ToString()
						select row).Last());
					DataRow dataRow = dataAcess.Presentation.GridSummaryRows.Mark(dtRows.NewRow());
					dataRow[0] = dataTypes.FormatNumber(num);
					dataRow[1] = dataTypes.FormatNumber(num2);
					dataRow[2] = "الاجمالي";
					if (num3 + 1 < dtRows.Rows.Count)
					{
						dtRows.Rows.InsertAt(dataRow, num3 + 1);

					}
					else
					{
						dtRows.Rows.Add(dataRow);

					}
					num3++;
					if (num2 - num != 0.0)
					{
						dataRow = dataAcess.Presentation.GridSummaryRows.Mark(dtRows.NewRow());
						dataRow[0] = ((num2 - num < 0.0) ? dataTypes.FormatNumber(Math.Abs(num2 - num)) : "");
						dataRow[1] = ((num2 - num > 0.0) ? dataTypes.FormatNumber(num2 - num) : "");
						ToWord toWord = new ToWord(Convert.ToDecimal(Math.Abs(num2 - num)), currencyInf.Currencys(dtAllCurrencies.Rows[i]["currencyName"].ToString()));
						dataRow["البيان"] = ((num2 - num < 0.0) ? "الرصيد عليكم " : "الرصيد لكم ") + toWord.ConvertToArabic();
						dataRow[2] = "الرصيد";
						if (dtRows.Columns.Contains("حالته"))
						{
							dataRow["حالته"] = ((num2 - num < 0.0) ? "عليه" : ((num2 - num > 0.0) ? "له" : "صفر"));
						}
						if (num3 + 1 < dtRows.Rows.Count)
						{
							dtRows.Rows.InsertAt(dataRow, num3 + 1);

						}
						else
						{
							dtRows.Rows.Add(dataRow);

						}
					}
				}
			}
			else if (dtRows.Columns.Contains("المقابل مدين"))
			{
				double num4 = (from DataRow row in dtRows.Rows
					where row["المقابل مدين"].ToString() != "" && row["المقابل مدين"] != null
					select dataTypes.getDouble(row["المقابل مدين"].ToString())).Sum();
				double num5 = (from DataRow row in dtRows.Rows
					where row["المقابل دائن"].ToString() != "" && row["المقابل دائن"] != null
					select dataTypes.getDouble(row["المقابل دائن"].ToString())).Sum();
				DataRow dataRow2 = dataAcess.Presentation.GridSummaryRows.Mark(dtRows.NewRow());
				dataRow2["العملة"] = "الاجمالي";
				dataRow2["المقابل مدين"] = dataTypes.FormatNumber(num4);
				dataRow2["المقابل دائن"] = dataTypes.FormatNumber(num5);
				dtRows.Rows.Add(dataRow2);

				dataRow2 = dataAcess.Presentation.GridSummaryRows.Mark(dtRows.NewRow());
				dataRow2["العملة"] = "الرصيد";
				dataRow2["المقابل مدين"] = ((num5 - num4 < 0.0) ? dataTypes.FormatNumber(Math.Abs(num5 - num4)) : "");
				dataRow2["المقابل دائن"] = ((num5 - num4 > 0.0) ? dataTypes.FormatNumber(num5 - num4) : "");
				dtRows.Rows.Add(dataRow2);

			}
		}

		private void dgvSelection()
		{
			if (superTabControl1.SelectedIndex != 1) return;
			DataRow row = CurrentStatementRow;
			btnPrintOne2.IsEnabled = row != null;
			var document = StatementDocuments.FromDataRow(row);
			btnEditDoc.IsEnabled = document != null;
			bool hasBalance = RowHasBalance(row);
			btnEditDoc2.IsEnabled = document != null && hasBalance;
			string status = hasBalance ? Convert.ToString(row["Conf"]) : "";
			btnEditDoc2.Content = status == "1" || status == "2" ? "الغاء المطابقة" : "مطابقة";
			if (status == "1" && !ReferenceEquals(lastSelectedRow, row))
				msg.errorMsg("هناك خطأ في مطابقة المستند تم التعديل في وقت سابق لتاريخ المطابقة");
			lastSelectedRow = row;
		}

		private void btnEditDoc_Click(object sender, EventArgs e)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			if (superTabControl1.SelectedIndex != 1) return;
			var document = StatementDocuments.FromDataRow(CurrentStatementRow);
			if (document == null) return;
			try
			{
				if (StatementDocuments.OpenRequested?.Invoke(document) != true)
					msg.errorMsg("تعذر فتح المستند المحدد. تحقق من نوع المستند وصلاحية عرضه.");
			}
			catch (Exception ex) { msg.errorMsg("تعذر فتح المستند المحدد: " + ex.Message); }
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private async void btnRefersh_Click(object sender, EventArgs e)
		{
			using var pinned = EntryFieldPins.Preserve(this);
			if (dtp_1.TryCommit() && (!dtpTo_1.IsEnabled || dtpTo_1.TryCommit()))
				await RunReportAsync(getAllAccountReport);
		}

		private void chkHideEradat_CheckedChanged(object sender, EventArgs e)
		{
			CheckBox checkBox = (CheckBox)sender;
			CheckBox checkBox2 = checkBox;
			checkBox2.Foreground = checkBox2.IsChecked == true ? Brushes.Black : Brushes.DarkGray;
			if (checkBox == chkHideEradat)
			{
				if (checkBox.IsChecked.GetValueOrDefault())
				{
					showEradatChecked = chkShowEradatDetails.IsChecked.GetValueOrDefault();
					chkShowEradatDetails.IsChecked = false;
					chkShowEradatDetails.IsEnabled = false;
				}
				else
				{
					chkShowEradatDetails.IsChecked = showEradatChecked;
					chkShowEradatDetails.IsEnabled = Allowed(chkShowEradatDetails);
				}
			}
		}

		private void txtAccountName_TextChanged(object sender, EventArgs e)
		{
			if (!txtAccountName.IsKeyboardFocused || dtAllSelectedAccounts == null) return;
			FilterAccountSearch(txtAccountName.Text.Trim());
		}

		private void FilterAccountSearch(string query)
		{
			var matches = dtAllSelectedAccounts.Clone();
			foreach (DataRow row in dtAllSelectedAccounts.Rows)
			{
				if (row.RowState != DataRowState.Deleted && AccountTypingSearch.Matches(
					Convert.ToString(row["accountName"]), Convert.ToString(row["accountNumber"]), query, matchAnywhere: true))
					matches.ImportRow(row);
			}
			lbxAccounts.ItemsSource = matches.DefaultView;
			lbxAccounts.DisplayMemberPath = "accountName";
			lbxAccounts.SelectedValuePath = "id";
		}

		private void cmbRptType1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbRptType1.SelectedIndex == 2 && cmbCurrency1.Items.Count > 1 && cmbCurrency1.SelectedIndex == 0)
			{
				cmbCurrency1.SelectedIndex = 1;
			}
		}

		private void cmbShowType1_SelectedIndexChanged(object sender, EventArgs e)
		{
			var choice = (ComboBox)sender;
			bool all = choice == cmbShowType1;
			var editor = all ? dtp_1 : dtp_2;
			var end = all ? dtpTo_1 : dtpTo_2;
			bool range = DateFilterMode.IsRange(choice.SelectedValue, null);
			(all ? view.AllEnd : view.SingleEnd).Visibility = range ? Visibility.Visible : Visibility.Collapsed;
			end.IsEnabled = range && Allowed(end);
			editor.PeriodFormat = choice.SelectedIndex == 3 ? DatePeriodFormat.Month :
				choice.SelectedIndex == 4 ? DatePeriodFormat.Year : DatePeriodFormat.Day;
		}

		private void superTabControl1_SelectedTabChanged(object sender, SelectionChangedEventArgs e)
		{
			if (e.Source != superTabControl1) return;
			BindLedger(null);
			bool single = superTabControl1.SelectedIndex == 1;
			view.PositionBranch(single);
			btnRefresh2.IsDefault = single;
			btnRefersh.IsDefault = !single;
			if (single) getLstAccounts();
		}

		private void getLstAccounts()
		{
			var selected = new HashSet<string>(accountTree.CheckedLeaves(), StringComparer.Ordinal);
			if (selectedAccounts != null && selectedAccounts.SetEquals(selected)) return;
			selectedAccounts = selected;
			dtAllSelectedAccounts = dtLbxAccounts.Clone();
			foreach (DataRow row in dtLbxAccounts.Rows)
				if (row.RowState != DataRowState.Deleted && selected.Contains(Convert.ToString(row["id"])))
					dtAllSelectedAccounts.ImportRow(row);
			BindAccounts(dtAllSelectedAccounts);
		}

		private void txtAccountName_Enter(object sender, EventArgs e)
		{
			getLstAccounts();
		}

		private void lbxAccounts_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (lbxAccounts.IsKeyboardFocusWithin && lbxAccounts.SelectedIndex >= 0)
			{
				txtAccountName.Text = AccountName;
			}
		}

		private async void buttonX2_Click(object sender, EventArgs e) => await RefreshSingleStatementAsync();

		private async Task RefreshSingleStatementAsync()
		{
			using var pinned = EntryFieldPins.Preserve(this);
			if (lbxAccounts.SelectedIndex < 0 || txtAccountName.Text.Trim() == "")
			{
				msg.errorMsg("يجب تحديد حساب اولا\u064b");
				dataAcess.Presentation.NativeInputState.Focus(txtAccountName);
				return;
			}
			if (cmbCurrency2.SelectedIndex < 0)
			{
				msg.errorMsg("يجب تحديد نوع التقرير اولا\u064b");
				dataAcess.Presentation.NativeInputState.Focus(cmbCurrency2);
				return;
			}
			if (dtp_2.TryCommit() && (!dtpTo_2.IsEnabled || dtpTo_2.TryCommit())) await RunReportAsync(getOneAccountReport);
		}

		private void txtAccountName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key != Key.Down) return;
			if (lbxAccounts.Items.Count > 0)
			{
				if (lbxAccounts.SelectedIndex < 0) lbxAccounts.SelectedIndex = 0;
				lbxAccounts.UpdateLayout();
				(lbxAccounts.ItemContainerGenerator.ContainerFromIndex(lbxAccounts.SelectedIndex) as ListBoxItem)?.Focus();
				txtAccountName.Text = AccountName;
			}
			e.Handled = true;
		}

		private void cmbCurrency2_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool detailMode = cmbCurrency2.SelectedIndex > 0;
			chkWithDetials.IsEnabled = detailMode && Allowed(chkWithDetials);
			chkWithDetials.IsChecked = detailMode && !singleBalanceManuallyDisabled;
			chkInvoiceDetails.IsEnabled = detailMode && Allowed(chkInvoiceDetails);
			chkWithoutBackAmount.IsEnabled = detailMode && Allowed(chkWithoutBackAmount);
			if (!detailMode) chkWithoutBackAmount.IsChecked = false;
			if (cmbShowType2.Items.Count > (detailMode ? 1 : 0)) cmbShowType2.SelectedIndex = detailMode ? 1 : 0;
		}

		private void chkWithDetials_CheckedChanged(object sender, EventArgs e)
		{
			CheckBox checkBox = (CheckBox)sender;
			CheckBox checkBox2 = checkBox;
			checkBox2.Foreground = checkBox2.IsChecked == true ? Brushes.Black : Brushes.DarkGray;
		}

		private StatementPrint CapturePrintHeading(bool single)
		{
			bool summary = single ? cmbCurrency2.SelectedIndex == 0 : cmbRptType1.SelectedIndex == 1;
			string name = single ? (summary ? "كشف حساب إجمالي" : "كشف حساب تفصيلي")
				: new[] { "كشف كافة الحسابات", "كشف إجمالي كافة الحسابات", "كشف كافة الحسابات محوّلاً إلى عملة واحدة" }[cmbRptType1.SelectedIndex];
			string period = single
				? StatementPrint.Period(cmbShowType2.SelectedIndex, dtp_2.Value, dtpTo_2.Value)
				: StatementPrint.Period(cmbShowType1.SelectedIndex, dtp_1.Value, dtpTo_1.Value);
			string currency = single ? (cmbCurrency2.SelectedIndex > 1 ? cmbCurrency2.Text : "كافة العملات")
				: (cmbCurrency1.SelectedIndex > 0 ? cmbCurrency1.Text : "كافة العملات");
			return new StatementPrint(name + BranchRecordScreen.ReportBranch(this) + Environment.NewLine + period, currency,
				single ? lbxAccounts.SelectedItem as DataRowView : null);
		}

		private async void print(int type)
		{
			var statement = printedStatement;
			var table = ledgerTable;
			if (statement == null || table == null) return;
			await RunReportAsync(token => statement.ShowAsync(table, type == 0 ? null : PrintRows(type), token),
				"جاري تجهيز التقرير ...");
		}

		private void btnPrintOne1_Click(object sender, EventArgs e)
		{
			if (dgv.SelectedCells.Count > 0) print(1);
		}

		private void btnPrintAll2_Click(object sender, EventArgs e)
		{
			print(0);
		}

		private void btnPrintOne2_Click(object sender, EventArgs e)
		{
			if (dgv.SelectedCells.Count > 0) print(1);
		}

		private void btnPrintAll1_Click(object sender, EventArgs e)
		{
			print(0);
		}

		private void btnEditDoc2_Click(object sender, EventArgs e)
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			DataRow row = CurrentStatementRow;
			if (!RowHasBalance(row) || StatementDocuments.FromDataRow(row) == null) return;
			if (Convert.ToString(btnEditDoc2.Content) == "مطابقة")
			{
				string text = Requests.SetData("insert into tblConforming (EntryID,AccountID,Balance,CurrencyID,State,TheDate,Notes,UserID,EnterTime) values(" + row["EntryID"]?.ToString() + "," + lbxAccounts.SelectedValue?.ToString() + "," + row["الرصيد"].ToString().Trim().Replace(",", "") + ",(select top 1 id from tblCurrencies where currencyName='" + row["Currency"].ToString() + "'),'" + row["حالته"].ToString() + "',(select top 1 thedate from tblentries as e,tblentriesdetails as ed where ed.parentid=e.id and ed.accountid=" + lbxAccounts.SelectedValue?.ToString() + " and ed.parentid=" + row["EntryId"].ToString() + " and e.doctype='" + row["العملية"].ToString() + "'),''," + clsSettings.userID + ",'" + BusinessDate.SqlTimestamp(DateTime.Now) + "')");
				if (text == "ok")
				{
					row["Conf"] = "2";
					UpdateCurrentRowTone();

					System.Windows.MessageBox.Show("تمت العملية بنجاح", "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);
				}
				else
				{
					System.Windows.MessageBox.Show(text);
				}
				return;
			}
			MessageBoxResult dialogResult = System.Windows.MessageBox.Show("هل انت متأكد من الغاء المطابقة؟", "تحذير", MessageBoxButton.YesNo, MessageBoxImage.Exclamation);
			if (dialogResult == MessageBoxResult.Yes)
			{
				string text2 = Requests.SetData("delete from tblConforming where entryId=" + row["EntryID"]?.ToString() + " and AccountID=" + lbxAccounts.SelectedValue);
				if (text2 == "ok")
				{
					string text3 = ((row["البيان"] != null) ? row["البيان"].ToString() : "");
					row["البيان"] = text3.Replace("خطأ في الرصيد المطابق/", "");
					row["Conf"] = "0";
					UpdateCurrentRowTone();

					System.Windows.MessageBox.Show("تمت العملية بنجاح", "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);
				}
				else
				{
					System.Windows.MessageBox.Show(text2);
				}
			}
		}

	}
}
