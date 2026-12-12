namespace Station_System.PL
{
    internal static class StockReportQuantities
    {
        internal static string Sources(string stationFilter, string amanatFilter) => @"
SELECT m.id AS materialID,m.materialName,SUM(ed.quitity) AS quantity
FROM dbo.tblStation_EntriesDetails ed
JOIN dbo.tblMaterials m ON m.id=ed.materialID
JOIN dbo.tblEntries en ON en.id=ed.entryID
WHERE 1=1 " + stationFilter + @"
GROUP BY m.id,m.materialName
UNION ALL
SELECT m.id,m.materialName,SUM(inS.quantity)
FROM dbo.tblAmanatStore inS
JOIN dbo.tblMaterials m ON m.id=inS.materialID
JOIN dbo.tblAccounts ac ON ac.id=inS.accountID
WHERE 1=1 " + amanatFilter + @"
GROUP BY ac.accountName,m.id,m.materialName
HAVING SUM(inS.quantity)<>0";
    }
}
