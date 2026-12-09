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

        internal static string Currency(bool buy, bool edit)
        {
            const string rates = @"DECLARE @rate1 float,@rate2 float,@foreign float,@counter float,@difference float;
                SELECT @rate1=ExchangePrice FROM dbo.tblCurrencies WHERE ID=@cu_id1;
                SELECT @rate2=ExchangePrice FROM dbo.tblCurrencies WHERE ID=@cu_id2;";
            const string originalRates = @"
                IF EXISTS(SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND CurrencyID=@cu_id1 AND AccountID<>@deffid)
                    SET @rate1=(SELECT MCAmount/Amount FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND CurrencyID=@cu_id1 AND AccountID<>@deffid);
                IF EXISTS(SELECT 1 FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND CurrencyID=@cu_id2 AND AccountID<>@deffid)
                    SET @rate2=(SELECT MCAmount/Amount FROM dbo.tblEntriesDetails WHERE ParentID=@entry AND CurrencyID=@cu_id2 AND AccountID<>@deffid);";
            return rates + (edit ? originalRates : "") +
                "SET @foreign=CONVERT(float,@amount)*@rate1; SET @counter=CONVERT(float,@total_amount)*@rate2; " +
                (buy ? Debit("@acco_id","-CONVERT(float,@amount)","-@foreign") + Debit("@acco_id","CONVERT(float,@total_amount)","@counter") +
                        "SET @difference=ROUND(@foreign-@counter,3);"
                     : Debit("@acco_id","CONVERT(float,@amount)","@foreign") + Debit("@acco_id","-CONVERT(float,@total_amount)","-@counter") +
                        "SET @difference=ROUND(@counter-@foreign,3);") +
                Debit("@deffid","@difference","@difference");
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
