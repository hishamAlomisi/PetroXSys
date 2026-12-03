param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'))
$ErrorActionPreference='Stop'
if([Environment]::Is64BitProcess -or [Threading.Thread]::CurrentThread.ApartmentState -ne 'STA'){
    & "$env:WINDIR/SysWOW64/WindowsPowerShell/v1.0/powershell.exe" -NoProfile -STA -ExecutionPolicy Bypass -File $PSCommandPath -Runtime $Runtime
    exit $LASTEXITCODE
}
Add-Type -AssemblyName System.Windows.Forms,PresentationFramework,PresentationCore,WindowsBase,WindowsFormsIntegration
$bin=(Resolve-Path $Runtime).Path
$data=[Reflection.Assembly]::LoadFrom((Join-Path $bin 'dataAcess.dll'))
$app=[Reflection.Assembly]::LoadFrom((Join-Path $bin 'PetroX.exe'))
$flags=[Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
function Check($condition,[string]$message){if(!$condition){throw $message}; Write-Output "PASS $message"}
function Field($owner,[string]$name){$owner.GetType().GetField($name,$flags).GetValue($owner)}
Add-Type -ReferencedAssemblies System.Windows.Forms,System.Drawing -TypeDefinition @'
using System;
using System.Windows.Forms;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
public static class OfflineEntry {
    const BindingFlags All=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
    [DllImport("user32.dll")] public static extern IntPtr GetFocus();
    public static Form Make(Type type){
        var form=(Form)FormatterServices.GetUninitializedObject(type);
        var init=new DynamicMethod("OfflineBase",typeof(void),new[]{typeof(object)},type,true);
        var il=init.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass,type.BaseType);
        il.Emit(OpCodes.Call,type.BaseType.GetConstructor(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,Type.EmptyTypes,null)); il.Emit(OpCodes.Ret);
        ((Action<object>)init.CreateDelegate(typeof(Action<object>)))(form);
        type.GetMethod("InitializeComponent",All).Invoke(form,null);
        var events=(EventHandlerList)typeof(Component).GetProperty("Events",All).GetValue(form,null);
        foreach(var name in new[]{"EVENT_LOAD","EVENT_SHOWN","EVENT_ACTIVATED"}){
            var key=typeof(Form).GetField(name,All);
            if(key!=null && events[key.GetValue(null)]!=null)events.RemoveHandler(key.GetValue(null),events[key.GetValue(null)]);
        }
        return form;
    }
    public static string Line(TextBox box){
        IntPtr buf=Marshal.AllocHGlobal(512);
        try {
            Marshal.WriteInt16(buf,255);
            int length=SendMessage(box.Handle,0xC4,IntPtr.Zero,buf).ToInt32();
            return Marshal.PtrToStringUni(buf,length);
        }finally{Marshal.FreeHGlobal(buf);}
    }
    public static void TypeText(IntPtr edit,string value){
        foreach(char ch in value){
            SendMessage(edit,0x102,(IntPtr)ch,IntPtr.Zero);Application.DoEvents();
        }
    }
    public static void Tab(){
        IntPtr edit=GetFocus();
        if(edit==IntPtr.Zero || !PostMessage(edit,0x100,(IntPtr)Keys.Tab,IntPtr.Zero))throw new Exception("No active Tab target");
        PostMessage(edit,0x101,(IntPtr)Keys.Tab,IntPtr.Zero);
        Application.DoEvents();
    }
}
'@
function Display($form){
    $app.GetType('Station_System.PetroXDisplay').GetMethod('Apply',$flags).Invoke($null,@($form))
    $form.ShowInTaskbar=$false
    $form.Opacity=0
    $form.Show()
    $form.Activate()
    [Windows.Forms.Application]::DoEvents()
}
$form=[OfflineEntry]::Make($data.GetType('dataAcess.forms.frmSpending',$true))
try {
    $form.GetType().GetField('ev',$flags).SetValue($form,[dataAcess.events]::new())
    $amount=Field $form txtAmount
    [dataAcess.events]::addFocus($amount,$true,$true)
    Display $form
    [dataAcess.DisplayNumbers]::Places=3
    $amount.Text='2500.000000000000000000'
    $null=$amount.Focus()
    Check (([OfflineEntry]::Line($amount) -ceq '2500') -and $amount.Text -ceq '2500') 'Customer spending voucher shows 2500 while editing'
    $amount.Text='8285471.700000000200000000'
    Check (([OfflineEntry]::Line($amount) -ceq '8285471.7') -and $amount.Text -ceq '8285471.7000000002') 'Display precision preserves exact unchanged posting'
    $amount.SelectAll()
    [OfflineEntry]::TypeText($amount.Handle,'91.75')
    Check ($amount.Text -ceq '91.75') "Typing replaces the stored value ($($amount.Text))"
    $amount.SelectAll(); [OfflineEntry]::TypeText($amount.Handle,'91.7500')
    $null=(Field $form cmbCurrencies).Focus();$null=$amount.Focus()
    Check (([OfflineEntry]::Line($amount)) -ceq '91.75') 'Manually typed trailing zeros stay compact on refocus'
    $amount.Text='8.1267'
    [dataAcess.DisplayNumbers]::Places=2
    Check (([OfflineEntry]::Line($amount) -ceq '8.13') -and $amount.Text -ceq '8.1267') 'Precision change preserves the posting'
    $amount.Text='12345678901234567890.123456789012345678'
    Check ($amount.Text -ceq '12345678901234567890.123456789012345678') 'Unedited SQL decimals retain all significant digits'
    $amount.Text='8.1267'
    $amount.SelectAll(); $amount.SelectedText='8.13'
    Check ($amount.Text -ceq '8.13') 'Replacing a rounded display with the same text posts the new value'
    $amount.Text='2500'
    $account=Field $form cmbAccount
    $account.DropDownStyle='DropDown'
    $null=$account.Items.Add('احمد علي'); $null=$account.Items.Add('احمد حسن')
    $account.SelectedIndex=-1
    $account.Text=''
    $null=$account.Focus()
    $edit=$app.GetType('Station_System.PetroXCompactFields').GetMethod('GetComboEditHandle',$flags).Invoke($null,@($account))
    [OfflineEntry]::TypeText($edit,'احمد')
    Check ($account.Text -ceq 'احمد' -and $account.SelectionStart -eq 4) "Arabic typing with suggestions ($($account.Text))"
    $account.Select(2,0)
    [OfflineEntry]::TypeText($edit,'س')
    Check ($account.Text -ceq 'احسمد') 'Middle insertion preserves the chosen cursor'
    $account.Select(1,2)
    [OfflineEntry]::TypeText($edit,'ب')
    Check ($account.Text -ceq 'ابمد') 'A manual selection can be replaced'
    $null=$amount.Focus()
    $route=@('cmbCurrencies','cmbFund','cmbAccount','txtNote','dtpDate','cmbBranch','txtMnawlat')
    foreach($name in $route){
        $target=Field $form $name
        if(!$target.Enabled -or !$target.Visible){continue}
        [OfflineEntry]::Tab()
        $deadline=[Diagnostics.Stopwatch]::StartNew()
        while (!$target.ContainsFocus -and $deadline.ElapsedMilliseconds -lt 350) {
            [Windows.Forms.Application]::DoEvents();[Threading.Thread]::Sleep(5)
        }
        $focus=[Windows.Forms.Control]::FromChildHandle([OfflineEntry]::GetFocus())
        Check ($target.ContainsFocus) "Native Tab to $name (focused $($focus.Name))"
    }
    [OfflineEntry]::Tab()
    $action=[Windows.Forms.Control]::FromChildHandle([OfflineEntry]::GetFocus())
    Check ($action.GetType().Name -match 'Button') "Native action follows fields ($($action.Name))"
    $back=$app.GetType('Station_System.RecordTabOrder').GetMethod('Move',$flags)
    $null=$back.Invoke($null,@($form,$true))
    Check ((Field $form txtMnawlat).ContainsFocus) 'Reverse navigation returns to last input'
}finally{$form.Dispose()}
$plainHost=[Windows.Forms.Form]::new()
try{
    $plain=[Windows.Forms.ComboBox]::new()
    $plain.RightToLeft='Yes'; $plain.AutoCompleteMode='SuggestAppend';$plain.AutoCompleteSource='ListItems'
    $null=$plain.Items.Add('احمد علي')
    $plainHost.Controls.Add($plain)
    $app.GetType('Station_System.EditableComboSelection').GetMethod('AttachTree',$flags).Invoke($null,@($plainHost))
    $plainHost.ShowInTaskbar=$false;$plainHost.Opacity=0;$plainHost.Show();$plainHost.Activate()
    $plain.Text='الصندوق الرئيسي';$null=$plain.Focus()
    $edit=$app.GetType('Station_System.PetroXCompactFields').GetMethod('GetComboEditHandle',$flags).Invoke($null,@($plain))
    Check ($plain.SelectionLength -eq 0) 'A default combo value has no automatic selection'
    $plain.Text='';[OfflineEntry]::TypeText($edit,'احمد')
    Check ($plain.Text -ceq 'احمد') 'Standard editable combo preserves Arabic word order'
    $plain.SelectAll()
    Check ($plain.SelectedText -ceq 'احمد') 'Manual select-all in a combo remains available'
}finally{$plainHost.Dispose()}
# Exercise the notification form's bound account picker without running its database OnLoad.
$notifications=[Station_System.PL.frm_AccountNotifications]::new()
$filterHost=[Windows.Forms.Form]::new()
try{
    $combo=Field $notifications cmbAccount
    $filterHost.Controls.Add($combo)
    $rows=[Data.DataTable]::new()
    foreach($col in @('id','accountName','accountNumber','DisplayName')){$null=$rows.Columns.Add($col)}
    $null=$rows.Rows.Add('1','احمد علي','321','احمد علي');$null=$rows.Rows.Add('2','احمد حسن','322','احمد حسن')
    $notifications.GetType().GetField('accounts',$flags).SetValue($notifications,$rows)
    $combo.ValueMember='id';$combo.DisplayMember='DisplayName';$combo.DataSource=$rows.DefaultView
    $filterHost.ShowInTaskbar=$false;$filterHost.Opacity=0
    $app.GetType('Station_System.EditableComboSelection').GetMethod('AttachTree',$flags).Invoke($null,@($filterHost))
    $filterHost.Show();$filterHost.Activate();$null=$combo.Focus()
    $combo.SelectedIndex=-1;$combo.Text=''
    $handle=$app.GetType('Station_System.PetroXCompactFields').GetMethod('GetComboEditHandle',$flags).Invoke($null,@($combo))
    [OfflineEntry]::TypeText($handle,'احمد')
    Check ($combo.Text -ceq 'احمد') "Bound notification account search ($($combo.Text))"
    $null=[OfflineEntry]::PostMessage($handle,0x100,[IntPtr]40,[IntPtr]::Zero);[Windows.Forms.Application]::DoEvents()
    $null=[OfflineEntry]::PostMessage($handle,0x100,[IntPtr]13,[IntPtr]::Zero);[Windows.Forms.Application]::DoEvents()
    Check ($combo.SelectedValue -eq '2' -and $combo.Text -ceq 'احمد حسن') 'Choosing a notification suggestion commits its account ID' 
}finally{$filterHost.Dispose();$notifications.Dispose()}
$window=[Windows.Window]::new()
try{
    $receipt=[dataAcess.forms.ReceiptView]::new()
    $window.Content=$receipt; $window.ShowInTaskbar=$false; $window.Left=-9000; $window.Width=1000; $window.Height=600
    $window.Show();$null=$window.Activate();$window.UpdateLayout()
    $number=$receipt.FindName('Amount'); $number.SetNumber([decimal]'8285471.7000000002');$null=$number.Focus()
    [decimal]$posting=0
    Check ($number.Text -ceq '8285471.7' -and $number.TryNumber([ref]$posting) -and $posting -eq [decimal]'8285471.7000000002') 'WPF focused amount remains compact and exact'
    $receipt.FindName('Branch').IsEnabled=$false
    foreach($name in @('Currency','Fund','Account','Notes','EntryDate','Handler','Add')){
        $focused=[Windows.Input.Keyboard]::FocusedElement
        $key=[Windows.Input.KeyEventArgs]::new([Windows.Input.Keyboard]::PrimaryDevice,[Windows.PresentationSource]::FromVisual($focused),[Environment]::TickCount,[Windows.Input.Key]::Tab)
        $key.RoutedEvent=[Windows.Input.Keyboard]::KeyDownEvent
        $focused.RaiseEvent($key)
        $target=if($name -eq 'Add'){Field $receipt Add}else{$receipt.FindName($name)}
        Check ($target.IsKeyboardFocusWithin) "WPF Tab to $name (focused $([Windows.Input.Keyboard]::FocusedElement.Name))"
    }
}finally{$window.Close()}
$statement=[OfflineEntry]::Make($data.GetType('dataAcess.forms.frmAccountsReports',$true))
try{
    $currency=Field $statement cmbCurrency2
    $detail=Field $statement chkWithDetials
    $mode=Field $statement cmbShowType2
    $periods=[Data.DataTable]::new()
    $null=$periods.Columns.Add('code')
    $null=$periods.Rows.Add('to');$null=$periods.Rows.Add('day')
    $mode.BindingContext=[Windows.Forms.BindingContext]::new()
    $mode.ValueMember=$mode.DisplayMember='code'
    $mode.DataSource=$periods
    $currency.Items.AddRange(@('total','detail','YER'))
    $currency.SelectedIndex=0
    Check (!$detail.Checked) 'Summary currency mode'
    $currency.SelectedIndex=1
    Check $detail.Checked 'All currencies detailed'
    $currency.SelectedIndex=2
    Check $detail.Checked 'Specific currency detailed'
    Check ($statement.getStringReport().Contains('DECLARE @ShowBalance bit = 1')) 'Detailed statement query requests the running balance' 
    $detail.GetType().GetMethod('OnClick',$flags).Invoke($detail,@([EventArgs]::Empty))
    $currency.SelectedIndex=0;$currency.SelectedIndex=1
    Check (!$detail.Checked) 'Manual detailed balance opt-out survives currency selection'
    Check ($statement.getStringReport().Contains('DECLARE @ShowBalance bit = 0')) 'Statement query honors the opt-out'
}finally{$statement.Dispose()}
