using System;
using System.Data;
using System.Windows.Forms;
using Station_System.Properties;
using dataAcess;

namespace Station_System.BL
{
	internal class cls_gets
	{
		private static cls_login bl2 = new cls_login();

		public static string the_ProductsIDs = "0";

		public static string motbagiatAccount;

		public static string[] arrNul = new string[3] { "0", "", "." };


		public static void getFounds(ComboBox cmb_founds, string branchID)
		{
			bl2.getFounds(cmb_founds, branchID);
		}

		public static string getMotbgiatAccount(string accountID)
		{
			if (accountID != "" && accountID != "0")
			{
				motbagiatAccount = accountID;
			}
			motbagiatAccount = Station_System.Properties.Settings.Default.Ajoor;
			return motbagiatAccount;
		}

		public static string getAllProducts()
		{
			return "select convert(varchar,pp.id) as productID,(case when pp.productColor<>'' then  pp.ProductName_Arabic+' لون '+pp.productColor else pp.ProductName_Arabic end)+(case when groupName_Arabic like '%جوالات%' then case when pp.ProductName_English <>'' then '('+pp.ProductName_English+') ' else '' end+pp.productType else '' end) as productName,convert(varchar,pp.GroupID) as productGroup from tbl_ProductsAll pp,tbl_ProductGroups where pp.GroupID = tbl_ProductGroups.id  and productVisable='true'";
		}

		public static string getProductsSearch(string storageID)
		{
			return "select pp.id as[رقم], groupName_Arabic as [النوع],\r\n(case when productColor<>'' then  ProductName_Arabic+' لون '+productColor else ProductName_Arabic end)+(case when groupName_Arabic like '%جوالات%' then case when ProductName_English<>'' then  '('+ProductName_English+') ' else '' end+productType else '' end) as [اسم الصنف]\r\n, Barcode as [رقم الباركود],\r\ncase when (select COUNT(ps.id) from tbl_productStorage ps where ps.ProductID=pp.id)>0 then \r\n(select top 1 REPLACE(CONVERT(varchar(20),\r\n CAST(ABS(ps.BuyPrice) AS money), 1), '.00', '')+' ('+EnglishCode+') '  from tbl_productStorage ps,tblCurrencies where ps.ProductID=pp.id and ps.currencyId=tblCurrencies.id  order by ps.id desc) else '0' end as [سعر الشراء],\r\n(select case when count(view_storageQuintity.q1)>0 then max(view_storageQuintity.q1) else 0 end as qui  from view_storageQuintity where view_storageQuintity.productID=pp.id " + ((storageID != "") ? (" and view_storageQuintity.StorageID=" + storageID) : "") + ") as [الكمية]\r\n from tbl_ProductGroups , tbl_ProductsAll pp \r\nwhere pp.GroupID = tbl_ProductGroups.id and productVisable='true'";
		}

		public static string getBuyPrice(string proID, string UnitID, string ex_price)
		{
			DataTable dataTable = new DataTable();
			dataTable = Requests.getData("select top 1 tbl_productStorage.id as id,(tbl_productStorage.buyprice*tblcurrencies.exchangeprice)/" + ex_price + " as buyprice from tbl_productStorage,tblcurrencies where tbl_productStorage.currencyID=tblcurrencies.id and tbl_productStorage.productID=" + proID + " and tbl_productStorage.unitID=" + UnitID + " order by tbl_productStorage.id desc ");
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0][1].ToString();
			}
			return "";
		}

		public static string UpdateStatues()
		{
			the_ProductsIDs = "0";
			if (the_ProductsIDs == "0")
			{
				return "";
			}
			Requests.setDataWithTransaction("update tbl_ProductsAll  set productVisable='false' where id in(" + the_ProductsIDs + ") and (select case when count(v.q1)>0 then sum(v.q1) else 0 end from view_storageQuintity v where v.productID=tbl_ProductsAll.id)=0 and (select count(st.id) from tbl_productStorage st where st.productID=tbl_ProductsAll.id)>=2 and (select groupName_Arabic from tbl_ProductGroups where  tbl_ProductsAll.groupID=tbl_ProductGroups.id) like '%جوالات%';\r\n                update tbl_ProductsAll  set productVisable = 'true' where id in(" + the_ProductsIDs + ") and ((select count(st.id) from tbl_productStorage st where st.productID=tbl_ProductsAll.id)<=1 or (select case when count(v.q1)>0 then sum(v.q1) else 0 end from view_storageQuintity v where v.productID=tbl_ProductsAll.id) > 0) and (select groupName_Arabic from tbl_ProductGroups where tbl_ProductsAll.groupID = tbl_ProductGroups.id) like '%جوالات%';\r\n            ");
			the_ProductsIDs = "0";
			return "";
		}

		public static string getAccounts()
		{
			return bl2.getMordensCustomers();
		}

		public static void getstorage(ComboBox cmb_storage, string branchID)
		{
			bl2.getStorages(cmb_storage, branchID);
		}
	}
}
