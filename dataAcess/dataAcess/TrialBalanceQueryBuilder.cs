using System;
using System.Globalization;
using System.Text;

namespace dataAcess
{
	internal static class TrialBalanceQueryBuilder
	{
		internal static string Build(string accountFilter, DateTime periodStart, DateTime periodEndExclusive, int levelIndex, bool hideZero)
		{
			if (periodEndExclusive <= periodStart)
			{
				throw new ArgumentException("تاريخ نهاية الفترة يجب ألا يسبق تاريخ بدايتها.");
			}
			return BuildCore(accountFilter, periodStart, periodEndExclusive, levelIndex, hideZero);
		}

		internal static string BuildUntil(string accountFilter, DateTime periodEndExclusive, int levelIndex, bool hideZero)
		{
			return BuildCore(accountFilter, null, periodEndExclusive, levelIndex, hideZero);
		}

		private static string BuildCore(string accountFilter, DateTime? periodStart, DateTime periodEndExclusive, int levelIndex, bool hideZero)
		{
			string newValue = "CONVERT(datetime,'" + periodEndExclusive.ToString("yyyyMMdd HH:mm:ss.fff", CultureInfo.InvariantCulture) + "',121)";
			string newValue2;
			string newValue3;
			if (periodStart.HasValue)
			{
				string text = "CONVERT(datetime,'" + periodStart.Value.ToString("yyyyMMdd HH:mm:ss.fff", CultureInfo.InvariantCulture) + "',121)";
				newValue2 = "ma.theDate < " + text;
				newValue3 = "ma.theDate >= " + text;
			}
			else
			{
				newValue2 = "ma.doctype IN (N'رصيد إفتتاحي',N'رصيد افتتاحي')";
				newValue3 = "(ma.doctype IS NULL OR ma.doctype NOT IN (N'رصيد إفتتاحي',N'رصيد افتتاحي'))";
			}
			string newValue4 = ((levelIndex == 5) ? " AND a.accounttype=N'فرعي'" : ((levelIndex > 0) ? (" AND LEN(a.accountnumber)=" + levelIndex.ToString(CultureInfo.InvariantCulture)) : ""));
			string text2 = "SET NOCOUNT ON;\nIF OBJECT_ID(N'tempdb..#TrialBalanceLeaves') IS NOT NULL DROP TABLE #TrialBalanceLeaves;\n;WITH LeafAccounts AS (\nSELECT id AS accountID,accounttype,accountName,accountNumber\nFROM tblaccounts WHERE accountnumber > 0 AND accounttype=N'فرعي' {PROTECTED}\n), SelectedLeaves AS (\nSELECT * FROM LeafAccounts WHERE 1=1 {ACCOUNTS}\n), PostedEntries AS (\nSELECT d.AccountID,d.MCAmount,e.TheDate,e.DocType\nFROM tblEntriesDetails AS d\nINNER JOIN tblEntries AS e ON e.ID=d.ParentID\nWHERE e.Debited=1 AND e.TheDate < {END}\n), Ledger AS (\nSELECT a.accountID,a.accounttype,a.accountName,a.accountNumber,\n    COALESCE(SUM(CASE WHEN {OPENING}\n        THEN CONVERT(decimal(28,8),ma.mcAmount) ELSE 0 END),0) AS opening,\n    COALESCE(SUM(CASE WHEN {MOVEMENT} AND ma.mcAmount < 0\n        THEN -CONVERT(decimal(28,8),ma.mcAmount) ELSE 0 END),0) AS debit,\n    COALESCE(SUM(CASE WHEN {MOVEMENT} AND ma.mcAmount > 0\n        THEN CONVERT(decimal(28,8),ma.mcAmount) ELSE 0 END),0) AS credit\nFROM SelectedLeaves AS a\nLEFT JOIN PostedEntries AS ma ON ma.accountID=a.accountID\nGROUP BY a.accountID,a.accountName,a.accountNumber,a.accounttype\n), Balances AS (\nSELECT accountID,accounttype,accountName,accountNumber,\n    CONVERT(decimal(28,2),CASE WHEN opening < 0 THEN -opening ELSE 0 END) AS firstMaden,\n    CONVERT(decimal(28,2),CASE WHEN opening > 0 THEN opening ELSE 0 END) AS firstDaan,\n    CONVERT(decimal(28,2),debit) AS madeen,\n    CONVERT(decimal(28,2),credit) AS daeen,\n    CONVERT(decimal(28,2),CASE WHEN opening+credit-debit < 0 THEN -(opening+credit-debit) ELSE 0 END) AS lastMadden,\n    CONVERT(decimal(28,2),CASE WHEN opening+credit-debit > 0 THEN opening+credit-debit ELSE 0 END) AS lastDaeen\nFROM Ledger\n), EligibleLeaves AS (\nSELECT * FROM Balances WHERE 1=1 {HIDE}\n)\nSELECT * INTO #TrialBalanceLeaves FROM EligibleLeaves;\n;WITH ParentBalances AS (\nSELECT a.id AS accountID,a.accounttype,a.accountName,a.accountNumber,\n    COALESCE(SUM(l.firstMaden),0) AS firstMaden,COALESCE(SUM(l.firstDaan),0) AS firstDaan,\n    COALESCE(SUM(l.madeen),0) AS madeen,COALESCE(SUM(l.daeen),0) AS daeen,\n    COALESCE(SUM(l.lastMadden),0) AS lastMadden,COALESCE(SUM(l.lastDaeen),0) AS lastDaeen\nFROM tblaccounts AS a\nLEFT JOIN #TrialBalanceLeaves AS l ON LEFT(l.accountnumber,LEN(a.accountnumber))=a.accountnumber\n    AND l.accountnumber<>a.accountnumber\nWHERE a.accountnumber > 0 AND a.accounttype=N'رئيسي' {PROTECTED}\nGROUP BY a.id,a.accounttype,a.accountName,a.accountNumber\n), AccountRows AS (\nSELECT * FROM #TrialBalanceLeaves\nUNION ALL\nSELECT * FROM ParentBalances WHERE 1=1 {HIDE}\n), VisibleRows AS (\nSELECT * FROM AccountRows AS a WHERE 1=1 {LEVEL}\n), ReportRows AS (\nSELECT *,1 AS sort FROM VisibleRows\nUNION ALL\nSELECT CAST(NULL AS bigint),N'رئيسي',N'الاجمالي','',\n    COALESCE(SUM(firstMaden),0),COALESCE(SUM(firstDaan),0),\n    COALESCE(SUM(madeen),0),COALESCE(SUM(daeen),0),\n    COALESCE(SUM(lastMadden),0),COALESCE(SUM(lastDaeen),0),2\nFROM #TrialBalanceLeaves\n)\nSELECT {COLUMNS},accountnumber AS [رقم الحساب],\n    CASE WHEN accounttype=N'فرعي' THEN N'--------'+accountname ELSE accountname END AS [اسم الحساب],\n    CASE WHEN sort=2 THEN 0\n        WHEN accounttype=N'رئيسي' AND accountnumber IN ('1','2','3','4') THEN 1\n        WHEN accounttype=N'رئيسي' THEN 2 ELSE 100 END AS المستوى\nFROM ReportRows ORDER BY sort,accountNumber;\nDROP TABLE #TrialBalanceLeaves;";
			string[] array = new string[6] { "firstMaden", "firstDaan", "madeen", "daeen", "lastMadden", "lastDaeen" };
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(",\n");
				}
				stringBuilder.Append("CASE WHEN ").Append(array[i]).Append("<>0 THEN CONVERT(varchar(64),CAST(")
					.Append(array[i])
					.Append(" AS decimal(38,18))) ELSE '' END AS [عـ")
					.Append(i / 2 + 1)
					.Append(" \\n ")
					.Append((i % 2 == 0) ? "مدين" : "دائن")
					.Append("]");
			}
			return text2.Replace("{OPENING}", newValue2).Replace("{MOVEMENT}", newValue3).Replace("{END}", newValue)
				.Replace("{ACCOUNTS}", accountFilter ?? "")
				.Replace("{PROTECTED}", AccountVisibility.And("id"))
				.Replace("{LEVEL}", newValue4)
				.Replace("{HIDE}", hideZero ? " AND (firstMaden+firstDaan+madeen+daeen+lastMadden+lastDaeen)<>0" : "")
				.Replace("{COLUMNS}", stringBuilder.ToString());
		}
	}
}
