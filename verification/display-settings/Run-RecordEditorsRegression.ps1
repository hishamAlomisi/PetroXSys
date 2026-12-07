param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'))
$ErrorActionPreference='Stop'
if([Environment]::Is64BitProcess -or [Threading.Thread]::CurrentThread.ApartmentState -ne 'STA'){
    & "$env:WINDIR/SysWOW64/WindowsPowerShell/v1.0/powershell.exe" -NoProfile -STA -ExecutionPolicy Bypass -File $PSCommandPath -Runtime $Runtime
    exit $LASTEXITCODE
}
Add-Type -AssemblyName PresentationFramework,PresentationCore,WindowsBase
$bin=(Resolve-Path -LiteralPath $Runtime).Path
$null=[Reflection.Assembly]::LoadFrom((Join-Path $bin 'dataAcess.dll'))
$null=[Reflection.Assembly]::LoadFrom((Join-Path $bin 'PetroX.exe'))
function Check($pass,[string]$message){if(!$pass){throw $message}}
function Key($editor,[Windows.Input.Key]$key){
    $args=[Windows.Input.KeyEventArgs]::new([Windows.Input.Keyboard]::PrimaryDevice,[Windows.PresentationSource]::FromVisual($editor),[Environment]::TickCount,$key)
    $args.RoutedEvent=[Windows.Input.Keyboard]::PreviewKeyDownEvent
    $editor.RaiseEvent($args)
}
$window=[Windows.Window]::new()
$window.ShowInTaskbar=$false
$window.WindowStartupLocation='Manual'
$window.Left=-9000
$window.Width=950
$window.Height=520
try {
    $numericRows=[Data.DataTable]::new()
    $null=$numericRows.Columns.Add('price',[decimal])
    $null=$numericRows.Rows.Add([decimal]653555)
    $numericGrid=[Windows.Controls.DataGrid]::new()
    $numericGrid.AutoGenerateColumns=$false
    $priceColumn=[Windows.Controls.DataGridTextColumn]::new()
    $priceColumn.Header='السعر'
    $priceBinding=[Windows.Data.Binding]::new('price')
    $priceBinding.Mode='TwoWay'
    $priceBinding.UpdateSourceTrigger='LostFocus'
    $priceBinding.ValidatesOnExceptions=$true
    $priceColumn.Binding=$priceBinding
    $numericGrid.Columns.Add($priceColumn)
    $numericGrid.ItemsSource=$numericRows.DefaultView
    [dataAcess.Presentation.RecordNumberPresentation]::Attach($numericGrid)
    $window.Content=$numericGrid
    $window.Show()
    $window.UpdateLayout()
    $null=$window.Dispatcher.Invoke([Action]{},[Windows.Threading.DispatcherPriority]::Background)
    $numericItem=$numericRows.DefaultView[0]
    Check ($priceColumn.GetCellContent($numericItem).Text -ceq '653555') 'Editable WPF price display contains a zero fraction'
    $numericGrid.CurrentCell=[Windows.Controls.DataGridCellInfo]::new($numericItem,$priceColumn)
    Check ($numericGrid.BeginEdit()) 'WPF price could not enter edit mode'
    $window.UpdateLayout()
    $numericEditor=$priceColumn.GetCellContent($numericItem)
    Check ($numericEditor.Text -ceq '653555') 'WPF price editor contains a zero fraction'
    $numericEditor.Text='653556.25'
    $numericEditor.GetBindingExpression([Windows.Controls.TextBox]::TextProperty).UpdateSource()
    $null=$numericGrid.CommitEdit([Windows.Controls.DataGridEditingUnit]::Cell,$true)
    Check ($numericRows.Rows[0]['price'] -eq [decimal]653556.25) 'WPF numeric edit failed to preserve a nonzero fraction'
    Check $priceColumn.Binding.ValidatesOnExceptions 'Numeric presentation lost the original validation settings'
    $plainNumber=[dataAcess.Presentation.NumberBox]::new()
    $plainNumber.Text='653555.000000000000000000'
    Check ($plainNumber.Text -ceq '653555') 'WPF amount input contains a zero fraction'
    $window.Content=$null
    $numericRows.Dispose()
    foreach($view in @([dataAcess.forms.ReceiptView]::new(),[Station_System.PL.AmanatIncome.IncomeView]::new())){
        $window.Content=$view
        $window.Show()
        $window.UpdateLayout()
        foreach($name in @('Quantity','Percent','Amount')){
            $number=$view.FindName($name)
            if(!$number){continue}
            $number.Text='600.25'
            $number.Select(1,2)
            $input=[Windows.Input.TextComposition]::new([Windows.Input.InputManager]::Current,$number,'x')
            $typing=[Windows.Input.TextCompositionEventArgs]::new([Windows.Input.Keyboard]::PrimaryDevice,$input)
            $typing.RoutedEvent=[Windows.Input.TextCompositionManager]::PreviewTextInputEvent
            $number.RaiseEvent($typing)
            Check ($typing.Handled -and $number.Text -ceq '600.25') "$name accepted a letter"
            $data=[Windows.DataObject]::new([Windows.DataFormats]::UnicodeText,'12x')
            $paste=[Windows.DataObjectPastingEventArgs]::new($data,$false,[Windows.DataFormats]::UnicodeText)
            $number.RaiseEvent($paste)
            Check $paste.CommandCancelled "$name accepted a mixed paste"
            $number.Text='1.2.3'
            Check ($number.Text -ceq '600.25') "$name accepted a second decimal point"
            $number.Text='٥٠٬٠٠٠٫٥'
            [decimal]$value=0
            Check ($number.TryNumber([ref]$value) -and $value -eq 50000.5) "$name lost the Arabic decimal value"
        }
        if($view -is [dataAcess.forms.ReceiptView]){
            $widths=foreach($name in @('Amount','Fund','Account','Notes')){
                $field=$view.FindName($name).Parent
                $field.Template.FindName('CaptionBox',$field).ActualWidth
            }
            Check (($widths|Sort-Object -Unique).Count -eq 1) 'Receipt caption widths differ within their column'
            $currency=$view.FindName('Currency').Parent
            Check ($currency.Template.FindName('CaptionBox',$currency).ActualWidth -lt $widths[0]) 'Currency must size independently'
            $notes=$view.FindName('Notes')
            $notes.Text='دفعة'
            $filter=$view.FindName('Filter')
            $window.UpdateLayout()
            $bottom=$notes.Parent.TranslatePoint([Windows.Point]::new(0,$notes.Parent.ActualHeight),$view).Y
            Check ([Math]::Abs($bottom-$filter.TranslatePoint([Windows.Point]::new(0,$filter.ActualHeight),$view).Y) -le 2) 'Notes do not fill the trailing gap'
            $start=$notes.GetRectFromCharacterIndex(0)
            $caret=$notes.TranslatePoint($start.TopLeft,$view)
            $editorRight=$notes.TranslatePoint([Windows.Point]::new(0,0),$view)
            Check ([Math]::Abs($caret.X-$editorRight.X) -le 20 -and $start.Top -lt 8) 'Note text is not beside its caption at the top right'
        }
        foreach($date in @($view.FindName('EntryDate'),$view.FindName('Filter').Date)){
            $null=$date.ApplyTemplate()
            $editor=$date.Template.FindName('DateText',$date)
            $editor.Text='٢٠٢٨/٠٢/٢٩'
            Key $editor Enter
            Check ($date.Value -eq [DateTime]::new(2028,2,29)) 'Typed leap day'
            $monthStart=if($date.DayFirst){3}else{5}
            $editor.Select($monthStart,2)
            Key $editor Up
            Check ($date.Value -eq [DateTime]::new(2028,3,29)) 'Month arrow'
            $editor.Text='2027/02/29'
            Check (!$date.TryCommit()) 'Invalid date accepted'
            Key $editor Escape
            $expected=if($date.DayFirst){'29/03/2028'}else{'2028/03/29'}
            Check ($editor.Text -eq $expected) 'Escape did not restore date'
        }
    }
    Add-Type -AssemblyName System.Windows.Forms,WindowsFormsIntegration
    $product=[Station_System.PL.QuickSalesView].Assembly
    $flags=[Reflection.BindingFlags]'Public,NonPublic,Instance'
    $ledger=$product.GetType('Station_System.RecordLedger',$true)
    $gridOwner=[Windows.Forms.Form]::new()
    $history=[Activator]::CreateInstance($ledger,$flags,$null,@('history',$gridOwner),$null)
    $pumps=[Activator]::CreateInstance($ledger,$flags,$null,@('pumps',$gridOwner),$null)
    try {
        $quick=[Activator]::CreateInstance([Station_System.PL.QuickSalesView],$flags,$null,@($history,$pumps),$null)
        $page=$quick.Content
        $window.Content=$quick
        # Exercise the same native columns used for readings and subtotals in the invoice.
        $materials=[Data.DataTable]::new()
        $null=$materials.Columns.Add('id',[long])
        $null=$materials.Columns.Add('materialName')
        foreach($id in 1..12){$null=$materials.Rows.Add($id,"Material $id")}
        $rail=[Station_System.PL.MaterialSalesTotals]::new($materials)
        $page.SidePanel=$rail
        $pumps.AllowUserToAddRows=$true
        foreach($name in @('pumpID','materialID','القراءة السابقة','القراءة الحالية','فارق القراءة','سعر اللتر','القيمة','amanat')){
            $null=$pumps.Columns.Add($name,$name)
        }
        $null=$pumps.Rows.Add([object[]]@(1,1,10,22,10,100,1000,2))
        $null=$pumps.Rows.Add([object[]]@(2,1,40,70,30,200,6000,0))
        $null=$pumps.Rows.Add([object[]]@(3,1,40,'','',9999,'',0))
        $null=$pumps.Rows.Add([object[]]@(4,2,10,0,0,300,0,0))
        $null=$pumps.Rows.Add([object[]]@(0,1,0,99,40,999,7000,0))
        $null=$pumps.Rows.Add([object[]]@(0,0,0,99,40,999,7000,0))
        $update=$rail.GetType().GetMethod('Update',$flags)
        $format={param([decimal]$n) [dataAcess.DisplayNumbers]::Format($n,$true)}
        $update.Invoke($rail,@($pumps,$null,$null))
        $items=$rail.FindName('Materials').Items
        Check ($items.Count -eq 12 -and $items[1].PriceText -eq '0') 'Missing inactive material or counted empty reading'
        Check ($items[0].QuantityText -eq '40' -and $items[0].PriceText -eq '150' -and $items[0].ValueText -eq (& $format 7000)) 'Incorrect totals or average for different prices'
        $cell=$pumps.Rows[0].Cells['القراءة الحالية']
        $update.Invoke($rail,@($pumps,$cell,'32'))
        Check ($items[0].QuantityText -eq '50' -and $items[0].ValueText -eq (& $format 8000)) 'Live reading ignored deposit or previous reading'
        $update.Invoke($rail,@($pumps,$cell,''))
        Check ($items[0].PriceText -eq '200' -and $items[0].ValueText -eq (& $format 6000)) 'Clearing a reading retained the pump in the average'
        $update.Invoke($rail,@($pumps,$cell,'79228162514264337593543950335'))
        Check ($items[0].ValueText -eq '—') 'An out-of-range reading did not stay in the editor'
        $window.UpdateLayout()
        $scroll=$rail.Content
        Check ($scroll.ScrollableHeight -gt 0 -and $page.CustomLedger.ActualHeight -gt 30) 'Extra materials obscured the detail grid'
        $scroll.ScrollToBottom()
        $window.UpdateLayout()
        Check ($scroll.VerticalOffset -gt 0) 'Extra material cards cannot be reached'
        $pumps.Rows.Clear()
        $update.Invoke($rail,@($pumps,$null,$null))
        Check ($items[0].ValueText -eq '0' -and $items[0].PriceText -eq '0') 'Changing invoice retained totals'
        foreach($scale in @(1,1.5)){
            $quick.LayoutTransform=[Windows.Media.ScaleTransform]::new($scale,$scale)
            foreach($width in @(1280,760,540)){
                $window.Width=$width
                $window.UpdateLayout()
                $buttons=@($page.Buttons.Children | Sort-Object { [Windows.Controls.Grid]::GetColumn($_) } -Descending)
                Check (($buttons.Content -join ',') -ceq 'جديد,حفظ,تعديل,طباعة,إلغاء,خروج') 'Invoice action order'
                $tops=@($buttons|ForEach-Object {$_.TranslatePoint([Windows.Point]::new(0,0),$page).Y}|Sort-Object -Unique)
                Check ($tops.Count -eq 1 -and $pumps.Height -ge 30) 'Action row or remaining pump grid clipped'
                $tabs=$quick.FindName('Tabs')
                $tabs.SelectedIndex=1
                $window.UpdateLayout()
                Check ($quick.FindName('HistoryHost').IsVisible -and $history.Height -gt 30 -and !$page.Buttons.IsVisible) 'History must show its own grid and filter'
                $tabs.SelectedIndex=0
                $window.UpdateLayout()
            }
        }
        $quick.LayoutTransform=[Windows.Media.Transform]::Identity
        $window.Width=1280
        $page.SidePanel=$null
        $quick.GetType().GetMethod('ConfigureReturn',$flags).Invoke($quick,@())
        $window.UpdateLayout()
        Check ($quick.FindName('DistributeReturn').IsVisible -and !$quick.FindName('Worker').IsVisible -and !$page.SidePanel) 'Return fields or material cards'
        $card=$page.FindName('InputCard')
        $origin=$card.TranslatePoint([Windows.Point]::new(0,0),$page)
        Check ([Math]::Abs($origin.X-($page.ActualWidth-$card.ActualWidth)/2) -le 2) 'Return input card is off center'
    } finally {$window.Content=$null;$history.Dispose();$pumps.Dispose();$gridOwner.Dispose()}
    'Record editors and quick-entry layout passed.'
} finally {$window.Close()}

