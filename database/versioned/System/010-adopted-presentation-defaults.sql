SET XACT_ABORT ON;
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'PetroX.PresentationDefaults.2026-12-06',
    @LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
IF @lockResult<0 BEGIN RAISERROR(N'تعذر إضافة إعدادات العرض الافتراضية.',16,1); RETURN; END;
IF OBJECT_ID(N'dbo.tblPresentationDefaults',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblPresentationDefaults
    (
        ProfileKey nvarchar(80) NOT NULL CONSTRAINT PK_tblPresentationDefaults PRIMARY KEY,
        SettingsXml xml NOT NULL,
        CreatedUtc datetime2(3) NOT NULL CONSTRAINT DF_tblPresentationDefaults_CreatedUtc DEFAULT(SYSUTCDATETIME())
    );
END;
DECLARE @profile xml=N'<PetroXPresentationDefaults version="2026-12-06">
  <DisplaySettingsJson>{"ScreenBackArgb":-986896,"GridBackArgb":-1,"FieldBorderArgb":-6115398,"ButtonColorsConfigured":false,"ButtonFillAvailableSpace":true,"ScreenDesignPercent":80,"FieldLabelAlignment":0,"Title":{"FontFamily":"Segoe UI","FontSize":13.5,"FontStyle":1,"ForeArgb":-16777216,"BackArgb":16777215,"MarginLeft":0,"MarginTop":0,"MarginRight":0,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":0,"PaddingRight":0,"PaddingBottom":0},"Label":{"FontFamily":"Segoe UI","FontSize":9.75,"FontStyle":1,"ForeArgb":-16364466,"BackArgb":-723713,"MarginLeft":0,"MarginTop":0,"MarginRight":0,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":0,"PaddingRight":0,"PaddingBottom":0},"TextBox":{"FontFamily":"Segoe UI","FontSize":9.75,"FontStyle":0,"ForeArgb":-16777216,"BackArgb":-1,"MarginLeft":0,"MarginTop":0,"MarginRight":0,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":0,"PaddingRight":0,"PaddingBottom":0},"ComboBox":{"FontFamily":"Segoe UI","FontSize":9.75,"FontStyle":0,"ForeArgb":-16777216,"BackArgb":-1,"MarginLeft":0,"MarginTop":0,"MarginRight":0,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":0,"PaddingRight":0,"PaddingBottom":0},"GridHeader":{"FontFamily":"Segoe UI","FontSize":11,"FontStyle":1,"ForeArgb":-16777216,"BackArgb":-986896,"MarginLeft":0,"MarginTop":0,"MarginRight":0,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":0,"PaddingRight":0,"PaddingBottom":0},"GridCell":{"FontFamily":"Segoe UI","FontSize":9.75,"FontStyle":1,"ForeArgb":-16777216,"BackArgb":-1,"MarginLeft":0,"MarginTop":0,"MarginRight":0,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":5,"PaddingRight":0,"PaddingBottom":5},"DateTime":{"FontFamily":"Segoe UI","FontSize":10.5,"FontStyle":0,"ForeArgb":-16777216,"BackArgb":-1,"MarginLeft":0,"MarginTop":0,"MarginRight":0,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":0,"PaddingRight":0,"PaddingBottom":0},"MainMenu":{"FontFamily":"Tajawal","FontSize":10.5,"FontStyle":1,"ForeArgb":-1,"BackArgb":-16706490,"MarginLeft":0,"MarginTop":0,"MarginRight":0,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":0,"PaddingRight":0,"PaddingBottom":0},"Button":{"FontFamily":"Segoe UI","FontSize":9.75,"FontStyle":0,"ForeArgb":-16777216,"BackArgb":-986896,"MarginLeft":2,"MarginTop":0,"MarginRight":2,"MarginBottom":0,"PaddingLeft":0,"PaddingTop":0,"PaddingRight":0,"PaddingBottom":0}}</DisplaySettingsJson>
  <Navigation>
    <screen key="dataAcess.forms.frmBuyCurrencies">
      <field key="native:txtAmount" position="0" />
      <field key="native:cmbAccount" position="1" />
      <field key="native:txtNote" position="2" />
      <field key="native:cmbCurrencies" position="3" />
      <field key="native:txtPrice" position="4" />
      <field key="native:cmbValueCurrency" position="5" />
      <field key="native:txtValueAmount" position="6" />
      <field key="native:txtNumber" position="7" />
      <field key="native:dtpDate" position="8" />
      <field key="native:cmbBranch" position="9" />
      <field key="native:cmbCustomer" position="10" />
      <field key="native:cmbShowType" position="11" />
      <field key="native:dtpShow" position="12" />
      <field key="native:chkUser" position="13" />
    </screen>
    <screen key="dataAcess.forms.frmRecivingFound">
      <field key="wpf:receiptScreen/record/MoneyRow/Amount" position="0" />
      <field key="wpf:receiptScreen/record/MoneyRow/Currency" position="1" />
      <field key="wpf:receiptScreen/record/Fund" position="2" />
      <field key="wpf:receiptScreen/record/Account" position="3" />
      <field key="wpf:receiptScreen/record/Notes" position="4" />
      <field key="wpf:receiptScreen/record/EntryDate" position="5" />
      <field key="wpf:receiptScreen/record/Handler" position="6" />
      <field key="wpf:receiptScreen/record/Branch" position="7" />
      <field key="wpf:receiptScreen/record/Filter/Parts/ModeBorder/ModeControl" position="8" />
      <field key="wpf:receiptScreen/record/Filter/Parts/DateBorder/DateControl" position="9" />
      <field key="wpf:receiptScreen/record/UserOnly" position="10" />
    </screen>
    <screen key="dataAcess.forms.frmSimpleTies">
      <field key="wpf:customerVoucherScreen/record/MoneyRow/Amount" position="0" />
      <field key="wpf:customerVoucherScreen/record/MoneyRow/Currency" position="1" />
      <field key="wpf:customerVoucherScreen/record/FirstAccountField/FirstAccount" position="2" />
      <field key="wpf:customerVoucherScreen/record/SecondAccountField/SecondAccount" position="3" />
      <field key="wpf:customerVoucherScreen/record/Notes" position="4" />
      <field key="native:dtpDate" position="5" />
      <field key="wpf:customerVoucherScreen/record/EntryDate" position="6" />
      <field key="native:cmbFromAccount" position="7" />
      <field key="native:cmbToAccount" position="8" />
      <field key="native:cmbShowType" position="9" />
      <field key="native:txtAmount" position="10" />
      <field key="native:txtNote" position="11" />
      <field key="native:dtpShow" position="12" />
      <field key="native:cmbCurrencies" position="13" />
      <field key="native:cmbBranch" position="14" />
      <field key="native:txtNumber" position="15" />
      <field key="native:chkUser" position="16" />
      <field key="wpf:customerVoucherScreen/record/Branch" position="17" />
      <field key="wpf:customerVoucherScreen/record/HandlerField/Handler" position="18" />
      <field key="wpf:customerVoucherScreen/record/Filter/Parts/ModeBorder/ModeControl" position="19" />
      <field key="wpf:customerVoucherScreen/record/Filter/Parts/DateBorder/DateControl" position="20" />
      <field key="wpf:customerVoucherScreen/record/UserOnly" position="21" />
    </screen>
    <screen key="dataAcess.forms.frmSpending">
      <field key="wpf:customerVoucherScreen/record/MoneyRow/Amount" position="0" />
      <field key="wpf:customerVoucherScreen/record/MoneyRow/Currency" position="1" />
      <field key="wpf:customerVoucherScreen/record/FirstAccountField/FirstAccount" position="2" />
      <field key="wpf:customerVoucherScreen/record/SecondAccountField/SecondAccount" position="3" />
      <field key="native:txtMnawlat" position="4" />
      <field key="wpf:customerVoucherScreen/record/HandlerField/Handler" position="5" />
      <field key="wpf:customerVoucherScreen/record/Notes" position="6" />
      <field key="native:txtNumber" position="7" />
      <field key="native:dtpDate" position="8" />
      <field key="wpf:customerVoucherScreen/record/EntryDate" position="9" />
      <field key="native:cmbFund" position="10" />
      <field key="native:cmbAccount" position="11" />
      <field key="native:cmbShowType" position="12" />
      <field key="native:txtAmount" position="13" />
      <field key="native:txtNote" position="14" />
      <field key="native:dtpShow" position="15" />
      <field key="native:cmbCurrencies" position="16" />
      <field key="native:cmbBranch" position="17" />
      <field key="native:chkUser" position="18" />
      <field key="wpf:customerVoucherScreen/record/Branch" position="19" />
      <field key="wpf:customerVoucherScreen/record/Filter/Parts/ModeBorder/ModeControl" position="20" />
      <field key="wpf:customerVoucherScreen/record/Filter/Parts/DateBorder/DateControl" position="21" />
      <field key="wpf:customerVoucherScreen/record/UserOnly" position="22" />
    </screen>
  </Navigation>
  <Grids>
    <grid key="dataAcess.forms.frm_TrialBalance/dgv">
      <columns>
        <column key="رقم الحساب" width="86" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="عـ1 \n دائن" width="213" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="عـ1 \n مدين" width="188" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="عـ2 \n مدين" width="138" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="عـ2 \n دائن" width="138" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="عـ3 \n مدين" width="118" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="عـ3 \n دائن" width="118" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="اسم الحساب" width="446" hidden="0" alignment="Left" wrap="1" autoSize="0" />
      </columns>
    </grid>
    <grid key="dataAcess.forms.frmAccountsReports/dgv">
      <columns>
        <column key="[البيان]" width="727" hidden="0" alignment="Left" wrap="1" autoSize="0" />
        <column key="[التاريخ]" width="91" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[رقمها]" width="60" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[العملية]" width="156" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[العملة]" width="68" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[حالته]" width="57" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الرصيد]" width="117" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[دائن]" width="117" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[مدين]" width="117" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الحساب]" width="306" hidden="0" alignment="Left" wrap="0" autoSize="1" />
        <column key="[المقابل مدين]" width="117" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[المقابل دائن]" width="117" hidden="0" alignment="Center" wrap="0" autoSize="1" />
      </columns>
    </grid>
    <grid key="dataAcess.forms.frmRecivingFound/Ledger">
      <columns>
        <column key="[التاريخ]" width="91" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[ملاحظات]" width="460.175518471643" hidden="0" alignment="Left" wrap="1" autoSize="0" />
        <column key="[مبلغ الحساب]" width="108" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[عملة الدفع]" width="96" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[مبلغ الدفع]" width="93" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الدفع]" width="62" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الرقم]" width="60" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[عملة الحساب]" width="110" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[مناولة]" width="176.6037735849055" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="[الصندوق]" width="153" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[المستخدم]" width="89" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[اسم الحساب]" width="231" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الطبعات]" width="82" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[وقت الإدخال]" width="176.6037735849055" hidden="0" alignment="Center" wrap="0" autoSize="0" />
      </columns>
    </grid>
    <grid key="dataAcess.forms.frmSimpleTies/Ledger">
      <columns>
        <column key="[الرقم]" width="57" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[المبلغ]" width="103" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[من حساب]" width="306" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الى حساب]" width="231" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[التاريخ]" width="91" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[ملاحظات]" width="664.58966642872974" hidden="0" alignment="Left" wrap="1" autoSize="0" />
        <column key="[المستخدم]" width="86" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الطبعات]" width="76" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[وقت الإدخال]" width="151.41033357127003" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="[العملة]" width="66" hidden="0" alignment="Center" wrap="0" autoSize="1" />
      </columns>
    </grid>
    <grid key="dataAcess.forms.frmSpending/Ledger">
      <columns>
        <column key="[الصرف]" width="72" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الرقم]" width="60" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[مبلغ الصرف]" width="103" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[مبلغ الحساب]" width="108" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[التاريخ]" width="91" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[ملاحظات]" width="398.52050716354108" hidden="0" alignment="Left" wrap="1" autoSize="0" />
        <column key="[مناولة]" width="160.54794520547961" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="[الصندوق]" width="168" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[المستخدم]" width="89" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[اسم الحساب]" width="306" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[عملة الحساب]" width="110" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[عملة الصرف]" width="106" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="[الطبعات]" width="82" hidden="0" alignment="Right" wrap="0" autoSize="1" />
        <column key="[وقت الإدخال]" width="160.54794520547961" hidden="0" alignment="Center" wrap="0" autoSize="0" />
      </columns>
    </grid>
    <grid key="Station_System.PL.frm_accounts/dgv_accounts">
      <columns>
        <column key="ID" width="181.6" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="الحساب الأب" width="139.2" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="اسم الحساب" width="200" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="رقم الحساب" width="187.2" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="نوع الحساب" width="187.2" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="الحساب الختامي" width="169.6" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="المستخدم" width="196" hidden="0" alignment="Left" wrap="0" autoSize="0" />
        <column key="وقت الادخال" width="196.8" hidden="0" alignment="Left" wrap="0" autoSize="0" />
      </columns>
    </grid>
    <grid key="Station_System.PL.frm_TanksSetup/gridTanks">
      <columns>
        <column key="tankName" width="440" hidden="0" alignment="Right" wrap="0" autoSize="0" />
        <column key="materialName" width="196" hidden="0" alignment="Right" wrap="0" autoSize="0" />
        <column key="capacityLiters" width="114" hidden="0" alignment="Right" wrap="0" autoSize="1" />
        <column key="availableLiters" width="120" hidden="0" alignment="Right" wrap="0" autoSize="1" />
      </columns>
    </grid>
    <grid key="Station_System.PL.frmDailySalse3/dataGridViewX1">
      <columns>
        <column key="وقت الادخال" width="99" hidden="1" alignment="Center" wrap="0" autoSize="0" />
        <column key="المستخدم" width="83" hidden="1" alignment="Center" wrap="0" autoSize="0" />
        <column key="PaymentReport" width="100" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="رقم الفاتورة" width="116" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="قيمة الفاتورة" width="102" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="المدفوع" width="74" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="المتبقي" width="75" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="العملة" width="74" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="طريقة الدفع" width="122" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="الحساب" width="75" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="ملاحظات" width="79" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="التاريخ" width="70" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="الوردية" width="74" hidden="0" alignment="Center" wrap="0" autoSize="0" />
      </columns>
    </grid>
    <grid key="Station_System.PL.frmDailySalse3/dgvPumps">
      <columns>
        <column key="المادة" width="98" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="المضخة" width="170" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="رقم" width="55" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="القراءة السابقة" width="214" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="lastPrice" width="100" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="اسم العامل" width="137" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="سعر اللتر" width="103" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="القراءة الحالية" width="171" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="فارق القراءة" width="148" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="القيمة" width="187" hidden="0" alignment="Center" wrap="0" autoSize="0" />
        <column key="amanat" width="82" hidden="0" alignment="Center" wrap="0" autoSize="1" />
        <column key="الاجمالي" width="257" hidden="0" alignment="Center" wrap="0" autoSize="0" />
      </columns>
    </grid>
  </Grids>
</PetroXPresentationDefaults>';
IF NOT EXISTS(SELECT 1 FROM dbo.tblPresentationDefaults WITH(UPDLOCK,HOLDLOCK) WHERE ProfileKey=N'2026-12-06')
    INSERT dbo.tblPresentationDefaults(ProfileKey,SettingsXml) VALUES(N'2026-12-06',@profile);
IF NOT EXISTS(SELECT 1 FROM dbo.tblDisplaySettings WITH(UPDLOCK,HOLDLOCK) WHERE ID=1)
    INSERT dbo.tblDisplaySettings(ID,SettingsJson,Revision,UpdatedUtc,UpdatedByUserID)
    VALUES(1,@profile.value('(/PetroXPresentationDefaults/DisplaySettingsJson/text())[1]','nvarchar(max)'),1,GETUTCDATE(),NULL);
INSERT dbo.tblScreenNavigationOrder(ScreenKey,FieldKey,SortOrder,UpdatedByUserID)
SELECT screen.node.value('@key','nvarchar(180)'),field.node.value('@key','nvarchar(240)'),field.node.value('@position','int'),NULL
FROM @profile.nodes('/PetroXPresentationDefaults/Navigation/screen') AS screen(node)
CROSS APPLY screen.node.nodes('field') AS field(node)
WHERE NOT EXISTS(SELECT 1 FROM dbo.tblScreenNavigationOrder AS saved WITH(UPDLOCK,HOLDLOCK)
    WHERE saved.ScreenKey=screen.node.value('@key','nvarchar(180)'));
