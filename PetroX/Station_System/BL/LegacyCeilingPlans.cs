using dataAcess;

namespace Station_System.BL
{
    // Read-only projections of the signed ledger lines produced by the installed accounting procedures.
    internal static class LegacyCeilingPlans
    {
        private static string Debit(string account, string amount, string equivalent)
            => AccountCeilingPosting.ProposedLine(account, amount, equivalent);

        internal static string Voucher(bool inventory)
        {
            string value = inventory ? "CONVERT(float,@deff)" : "CONVERT(float,@amount)";
            string from = inventory ? "CASE WHEN CONVERT(float,@amount)<0 THEN @to_acco_id ELSE @from_acco_id END" : "@from_acco_id";
            string to = inventory ? "CASE WHEN CONVERT(float,@amount)<0 THEN @from_acco_id ELSE @to_acco_id END" : "@to_acco_id";
            return "DECLARE @rate float; SELECT @rate=ExchangePrice FROM dbo.tblCurrencies WHERE ID=@currency_id;" +
                Debit(from, "-" + value, "-(" + value + "*@rate)") + Debit(to, value, value + "*@rate");
        }

        internal static string Currency(bool buy, bool edit, bool configuredDifference = true)
        {
            const string rates = @"DECLARE @rate1 float,@rate2 float,@foreign float,@counter float,@difference float;
                SELECT @rate1=ExchangePrice FROM dbo.tblCurrencies WHERE ID=@cu_id1;
                SELECT @rate2=ExchangePrice FROM dbo.tblCurrencies WHERE ID=@cu_id2;";
            const string originalRates = @"
                IF EXISTS(SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND CurrencyID=@cu_id1 AND AccountID<>@deffid)
                    SET @rate1=(SELECT MCAmount/Amount FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND CurrencyID=@cu_id1 AND AccountID<>@deffid);
                IF EXISTS(SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND CurrencyID=@cu_id2 AND AccountID<>@deffid)
                    SET @rate2=(SELECT MCAmount/Amount FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND CurrencyID=@cu_id2 AND AccountID<>@deffid);";
            string difference = configuredDifference ? "@deffid" : (buy ? "90" : "91");
            string savedRates = configuredDifference ? originalRates : originalRates.Replace("AccountID<>@deffid", "AccountID NOT IN (90,91)");
            return rates + (edit ? savedRates : "") +
                "SET @foreign=CONVERT(float,@amount)*@rate1; SET @counter=CONVERT(float,@total_amount)*@rate2; " +
                (buy ? Debit("@acco_id","-CONVERT(float,@amount)","-@foreign") + Debit("@acco_id","CONVERT(float,@total_amount)","@counter") +
                        "SET @difference=ROUND(@foreign-@counter,3);"
                     : Debit("@acco_id","CONVERT(float,@amount)","@foreign") + Debit("@acco_id","-CONVERT(float,@total_amount)","-@counter") +
                        "SET @difference=ROUND(@counter-@foreign,3);") +
                Debit(difference,"@difference","@difference");
        }

        // The older procedure family also accepts document modes used by legacy installations.
        internal static string CurrencyDocument(string operation, bool configuredDifference, out long entry, string document)
        {
            string mode = (operation ?? "").Trim().ToLowerInvariant();
            bool append = mode.StartsWith("update", System.StringComparison.Ordinal);
            entry = append ? System.Convert.ToInt64(document) : 0;
            if (append) mode = mode.Substring("update".Length);
            if (mode == "buy" || mode == "sell") return Currency(mode == "buy",false,configuredDifference);

            const string rates = @"DECLARE @qty float,@total float,@baseQty float,@baseTotal float,@rate float;
                SELECT @qty=CONVERT(float,@amount),@total=CONVERT(float,@total_amount);
                SELECT @baseQty=@qty*ExchangePrice FROM dbo.tblCurrencies WHERE ID=@cu_id1;
                SELECT @rate=ExchangePrice FROM dbo.tblCurrencies WHERE ID=@cu_id2;
                SET @baseTotal=@total*@rate;";
            string asset = "@acco_id", other = "@source";
            string Quantity(string account,bool credit) => Debit(account,credit?"@qty":"-@qty",credit?"@baseQty":"-@baseQty");
            string Total(string account,bool credit) => Debit(account,credit?"@total":"-@total",credit?"@baseTotal":"-@baseTotal");
            string difference = configuredDifference ? "@deffid" : mode=="buygold" || mode=="importgoldajel" ? "@prop" : mode=="sellgold" ? "89" : "160";
            string Difference(bool buy)
            {
                string value = buy ? "ROUND(@baseQty-@baseTotal,3)" : "ROUND(@baseTotal-@baseQty,3)";
                return Debit(difference,value,value);
            }

            string lines;
            switch(mode)
            {
                case "buygold":
                    lines=Quantity(asset,false)+Total(other,true)+Difference(true); break;
                case "firstamount": case "importgoldfrombrock": case "export_intobrocken":
                    lines=Quantity(asset,false)+Quantity(other,true); break;
                case "exportgold":
                    lines=Quantity(asset,false)+Quantity(other,true)+Total(asset,true)+Total(difference,false); break;
                case "importgoldajel": case "importgold":
                    lines=Quantity(asset,false)+Quantity(other,true)+Total(other,true)+Total(difference,false);
                    if (mode=="importgold") lines+=Total("@prop",true)+Total(other,false);
                    break;
                case "sellgold":
                    lines=Quantity(other,true)+Total(asset,false)+Difference(false); break;
                case "sellgold2":
                    lines=Quantity(asset,true)+Total(asset,false)+Difference(false); break;
                case "salsebrocken_gold":
                    lines=Quantity(asset,true)+Total(other,false)+Difference(false); break;
                case "buynewgoldajel": case "buynewgold":
                    lines=Quantity(other,false)+Total(asset,true)+Difference(true);
                    if (mode=="buynewgold") lines+="IF @prop<>'0' BEGIN " +
                        Debit("@deb","-CONVERT(float,@prop)","-CONVERT(float,@prop)*@rate")+
                        Debit(asset,"CONVERT(float,@prop)","CONVERT(float,@prop)*@rate")+" END;";
                    break;
                case "buygold_frommored":
                    lines=Quantity(asset,false)+Total(asset,true)+Difference(true)+
                        "IF @deb=1 BEGIN "+Total(other,true)+Total(asset,false)+" END;"; break;
                case "mardodatsells":
                    // This installed branch tests @counter != NULL. Older servers can preserve ANSI_NULLS OFF.
                    lines=Quantity(other,false)+Total(asset,true)+@"
                        IF CONVERT(int,PARSENAME(CONVERT(varchar(50),SERVERPROPERTY('ProductVersion')),4))<14
                        AND OBJECTPROPERTY(OBJECT_ID('dbo.sp_AddSellbuycurrency2'),'ExecIsAnsiNullsOn')=0
                        INSERT #PetroXDebits SELECT @entry,d.AccountID,CONVERT(decimal(38,16),d.MCAmount)
                        FROM dbo.tblEntriesDetails d JOIN dbo.tblAccounts a ON a.ID=d.AccountID
                        WHERE d.ParentID=@deffid AND a.AccountNumber LIKE '412%' AND d.Amount>0 AND d.CurrencyID>0;"; break;
                default:
                    return "";
            }
            // These procedure modes append lines to an already-open parent on edit.
            return rates + lines + (append ? @"
                INSERT #PetroXDebits SELECT @entry,d.AccountID,-SUM(CONVERT(decimal(38,16),d.MCAmount))
                FROM dbo.tblEntriesDetails d WHERE d.ParentID=@entry AND d.Amount<0 AND EXISTS
                (SELECT 1 FROM #PetroXDebits p WHERE p.AccountID=d.AccountID) GROUP BY d.AccountID;" : "");
        }

        internal static string Transfer(bool edit)
        {
            string plan = @"DECLARE @amount float,@incoming float,@outgoing float,@base float,@baseIn float,@baseOut float;
                SELECT @amount=CONVERT(float,@Transfer_amount),@incoming=CONVERT(float,@incomming_comm),@outgoing=CONVERT(float,@Outgoing_comm);
                SELECT @base=@amount*ExchangePrice FROM dbo.tblCurrencies WHERE ID=@Transfer_currencyID;
                SELECT @baseIn=@incoming*ExchangePrice FROM dbo.tblCurrencies WHERE ID=@incommingComm_currencyID;
                SELECT @baseOut=@outgoing*ExchangePrice FROM dbo.tblCurrencies WHERE ID=@OutgoingComm_currencyID;";
            if (edit) plan += "INSERT #PetroXExcluded SELECT @incomming_id WHERE @incomming_id>0 UNION SELECT @outgoing_id WHERE @outgoing_id>0;";
            else plan += "IF @process_type='insert' BEGIN ";
            plan += "IF @insert_type IN ('outgoing','incomnig')" + (edit ? " AND @incomming_id>0" : "") + @" BEGIN
                IF @incoming<>0 AND @Transfer_currencyID=@incommingComm_currencyID BEGIN " +
                Debit("@incommingAccoID","-(@amount+@incoming)","-(@base+@baseIn)") + " END ELSE BEGIN " +
                Debit("@incommingAccoID","-@amount","-@base") + Debit("@incommingAccoID","-@incoming","-@baseIn") + " END " +
                Debit("CASE WHEN @insert_type='outgoing' THEN 84 ELSE 83 END","@incoming","@baseIn") +
                Debit("CASE WHEN @insert_type='outgoing' THEN 26 ELSE 25 END","@amount","@base") + " END ";
            plan += "IF @insert_type='outgoing'" + (edit ? " AND @outgoing_id>0" : "") + @" BEGIN
                IF @outgoing<>0 AND @Transfer_currencyID=@OutgoingComm_currencyID BEGIN " +
                Debit("@OutAgen_id","@amount+@outgoing","@base+@baseOut") + " END ELSE BEGIN " +
                Debit("@OutAgen_id","@amount","@base") + Debit("@OutAgen_id","@outgoing","@baseOut") + " END " +
                Debit("64","-@outgoing","-@baseOut") + Debit("26","-@amount","-@base") + " END ";
            return plan + (edit ? "" : " END ");
        }
    }
}
