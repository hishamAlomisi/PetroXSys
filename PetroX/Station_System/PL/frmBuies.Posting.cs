using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using System.Xml.Linq;
using dataAcess;

namespace Station_System.PL
{
    public partial class frmBuies
    {
        private SqlParameter[] PurchaseParameters(bool editing)
        {
            var lines = new XElement("lines");
            foreach (DataGridViewRow row in dgvPumps.Rows)
            {
                if (row.IsNewRow) continue;
                var storage = row.Cells["storageID"].Value;
                lines.Add(new XElement("line",
                    new XAttribute("n", row.Index),
                    new XAttribute("material", Convert.ToInt64(row.Cells["materialID"].Value)),
                    storage == null || storage == DBNull.Value ? null : new XAttribute("storage", Convert.ToInt64(storage)),
                    new XAttribute("quantity", Convert.ToDouble(row.Cells["الكمية"].Value)),
                    new XAttribute("price", Convert.ToDouble(row.Cells["سعر اللتر"].Value)),
                    new XAttribute("total", Convert.ToDouble(row.Cells["القيمة"].Value))));
            }
            return new[]
            {
                new SqlParameter("@existingEntry", SqlDbType.BigInt) { Value = editing ? long.Parse(billEntryID, CultureInfo.InvariantCulture) : 0L },
                new SqlParameter("@existingBill", SqlDbType.BigInt) { Value = editing ? long.Parse(BuyEntryID, CultureInfo.InvariantCulture) : 0L },
                new SqlParameter("@date", SqlDbType.Date) { Value = dtp.Value.Date },
                new SqlParameter("@entered", SqlDbType.VarChar, 30) { Value = BusinessDate.SqlTimestamp(DateTime.Now) },
                new SqlParameter("@user", SqlDbType.BigInt) { Value = Convert.ToInt64(clsSettings.userID) },
                new SqlParameter("@total", SqlDbType.Float) { Value = dataTypes.getDouble(txtAllAmount.Text) },
                new SqlParameter("@paid", SqlDbType.Float) { Value = dataTypes.getDouble(txtPayAmount.Text) },
                new SqlParameter("@balance", SqlDbType.Float) { Value = dataTypes.getDouble(txtPaidAmount.Text) },
                new SqlParameter("@rate", SqlDbType.Float) { Value = Convert.ToDouble(dtCurrencies.Rows[cmbCurrencies.SelectedIndex]["ExchangePrice"]) },
                new SqlParameter("@inventoryAccount", SqlDbType.BigInt) { Value = dataAcess.ConfiguredAccounts.Id("InventoryAccountNumber") },
                new SqlParameter("@currency", SqlDbType.BigInt) { Value = Convert.ToInt64(cmbCurrencies.SelectedValue) },
                new SqlParameter("@account", SqlDbType.BigInt) { Value = Convert.ToInt64(txtAccount.SelectedValue ?? throw new InvalidOperationException("اختر حساب الدفع.")) },
                new SqlParameter("@supplier", SqlDbType.BigInt) { Value = Convert.ToInt64(cmbMored.SelectedValue) },
                new SqlParameter("@paymentType", SqlDbType.NVarChar, -1) { Value = txtPushType.Text },
                new SqlParameter("@supplierName", SqlDbType.NVarChar, -1) { Value = cmbMored.Text },
                new SqlParameter("@driver", SqlDbType.NVarChar, -1) { Value = txtDriver.Text },
                new SqlParameter("@truck", SqlDbType.NVarChar, -1) { Value = txtTrakNumber.Text },
                new SqlParameter("@receiver", SqlDbType.NVarChar, -1) { Value = cmbReciever.Text },
                new SqlParameter("@supplierNote", SqlDbType.NVarChar, -1) { Value = txtMoredNote.Text },
                new SqlParameter("@note", SqlDbType.NVarChar, -1) { Value = txtNote.Text },
                new SqlParameter("@items", SqlDbType.Xml) { Value = lines.ToString(SaveOptions.DisableFormatting) }
            };
        }

        private const string PurchaseInvoiceSql = @"
DECLARE @EntryID bigint=@existingEntry, @bill bigint=@existingBill;
IF @EntryID=0
BEGIN
    INSERT dbo.tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear)
        VALUES (0,0,N'فاتورة مشتريات',0,@date,@note,@user,1,0,@entered,YEAR(@date));
    SET @EntryID=CONVERT(bigint,SCOPE_IDENTITY());
    INSERT dbo.tblBuiesEntries (billtotal,puyAmount,PaidAmount,currencyId,pushType,pushAccountID,moredAccountID,driverName,trakNumber,moredNote,receiverName,EntryID)
        VALUES (@total,@paid,@balance,@currency,@paymentType,@account,@supplier,@driver,@truck,@supplierNote,@receiver,@EntryID);
    SET @bill=CONVERT(bigint,SCOPE_IDENTITY());
    UPDATE dbo.tblEntries SET DocID=@bill,DocNumber=@bill,EntryNumber=@bill WHERE ID=@EntryID;
END
ELSE
BEGIN
    UPDATE dbo.tblBuiesEntries SET billtotal=@total,puyAmount=@paid,PaidAmount=@balance,currencyId=@currency,pushType=@paymentType,
        pushAccountID=@account,moredAccountID=@supplier,driverName=@driver,trakNumber=@truck,moredNote=@supplierNote,receiverName=@receiver
        WHERE ID=@bill AND EntryID=@EntryID;
    IF @@ROWCOUNT<>1 BEGIN RAISERROR(N'تغيرت فاتورة المشتريات. حدّث القائمة وأعد المحاولة.',16,1); RETURN; END;
    UPDATE dbo.tblEntries SET TheDate=@date,Notes=@note,UserID=@user,EnterTime=@entered,TheYear=YEAR(@date) WHERE ID=@EntryID;
    DELETE FROM dbo.tblStation_EntriesDetails WHERE EntryID=@EntryID;
    DELETE FROM dbo.tblBuiesEntriesDetails WHERE BuyEntryID=@bill;
    DELETE FROM dbo.tblEntriesDetails WHERE ParentID=@EntryID;
END;

DECLARE @rows TABLE (n int PRIMARY KEY,material bigint,storage bigint,quantity float,price float,total float);
INSERT @rows (n,material,storage,quantity,price,total)
SELECT item.value('@n','int'),item.value('@material','bigint'),item.value('@storage','bigint'),
       item.value('@quantity','float'),item.value('@price','float'),item.value('@total','float')
FROM @items.nodes('/lines/line') AS items(item);
INSERT dbo.tblStation_EntriesDetails (materialID,storageID,quitity,price,EntryID)
    SELECT material,storage,quantity,price,@EntryID FROM @rows ORDER BY n;
INSERT dbo.tblBuiesEntriesDetails (materialID,quantity,price,total,BuyEntryID)
    SELECT material,quantity,price,total,@bill FROM @rows ORDER BY n;

DECLARE @prices TABLE (material bigint PRIMARY KEY,price float);
INSERT @prices (material,price) SELECT r.material,r.price FROM @rows r
    JOIN (SELECT material,MAX(n) AS lastRow FROM @rows GROUP BY material) last ON last.lastRow=r.n;
DECLARE @updated TABLE (material bigint);
UPDATE p SET lastPrice=r.price OUTPUT inserted.materialID INTO @updated(material)
    FROM dbo.tblMaterialsPrices AS p JOIN @prices r ON r.material=p.materialID;
INSERT dbo.tblMaterialsPrices (materialID,lastPrice)
    SELECT r.material,r.price FROM @prices r WHERE NOT EXISTS (SELECT 1 FROM @updated u WHERE u.material=r.material);

DECLARE @number nvarchar(20)=CONVERT(nvarchar(20),@bill);
INSERT dbo.tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
    VALUES (@EntryID,-@total,@currency,-@total*@rate,@inventoryAccount,N'مقابل فاتورة شراء رقم '+@number+N' من '+@supplierName+N' '+@note,0,@user,@entered);
IF @total<>0 AND @paid=0
    INSERT dbo.tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
        VALUES (@EntryID,@total,@currency,@total*@rate,@account,N'مقابل قيمة فاتورة شراء آجل رقم '+@number+N' '+@note,0,@user,@entered);
ELSE
BEGIN
    INSERT dbo.tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
        VALUES (@EntryID,@paid,@currency,@paid*@rate,@account,N'مقابل قيمة فاتورة شراء رقم '+@number+N' '+@note,0,@user,@entered);
    IF @balance<>0
        INSERT dbo.tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
            VALUES (@EntryID,@balance,@currency,@balance*@rate,@supplier,N'مقابل فارق في القيمة في فاتورة شراء رقم '+@number+N' '+@note,0,@user,@entered);
END;";
    }
}
