using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;

internal static class RecordAppearanceRegression
{
    private const BindingFlags Members=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    private static Assembly product;
    private static string output;
    private static void Check(bool ok,string message) { if(!ok) throw new Exception(message); }
    private static void Apply(Form form)
    { product.GetType("Station_System.PetroXDisplay").GetMethod("Apply",Members).Invoke(null,new object[]{form}); }
    private static Control Find(Control root,string name) { return root.Controls.Find(name,true).Single(); }
    private static void Capture(Control c,string name)
    {
        using (var bmp=new Bitmap(c.Width,c.Height))
        {
            c.DrawToBitmap(bmp,new Rectangle(Point.Empty,c.Size));
            bmp.Save(Path.Combine(output,name+".png"));
        }
    }
    private static void Defaults(float points)
    {
        var prefs=typeof(DisplayRegression).GetMethod("Defaults",Members).Invoke(null,null);
        foreach(string name in new[]{"Label","TextBox","ComboBox","Button","GridHeader","GridCell"})
        {
            var style=prefs.GetType().GetProperty(name).GetValue(prefs,null);
            style.GetType().GetProperty("FontSize").SetValue(style,points,null);
        }
        typeof(DisplayRegression).GetMethod("Current",Members).Invoke(null,new[]{prefs});
    }
    private static void SuppressLoad(Form form)
    { typeof(DisplayRegression).GetMethod("SuppressDatabaseDisplayEvents",Members).Invoke(null,new object[]{form}); }
    private static void FeeDialog()
    {
        var data=new DataTable();
        foreach(var name in new[]{"accountName","amount","notes","accountID"})data.Columns.Add(name);
        data.Rows.Add("أجور النقل","100","نقل المشتقات","1");
        data.Rows.Add("فوارق المشتريات","25.0000000002","","2");
        using(var form=(Form)Activator.CreateInstance(product.GetType("Station_System.PL.stationSystem.frmAddAjoor"),new object[]{data}))
        {
            form.ShowInTaskbar=false; form.Opacity=0;
            form.Load+=delegate {Apply(form);};
            Exception failure=null;
            form.Shown+=delegate {form.BeginInvoke(new Action(delegate {
                try
                {
                    var grid=(DataGridView)Find(form,"dgvAjoor");
                    var totals=(DataGridView)Find(form,"dataGridView1");
                    var actions=new[]{"buttonX3","buttonX2","buttonX4"}.Select(n=>Find(form,n)).ToArray();
                    var save=actions[0];
                    foreach(float points in new[]{9f,18f,9f})
                    {
                        Defaults(points);Apply(form);Application.DoEvents();
                        var positions=actions.Select(c=>form.PointToClient(c.PointToScreen(Point.Empty))).ToArray();
                        Check(positions.All(p=>p.Y==positions[0].Y && p.Y>=totals.Bottom),"fee actions outside one row under total");
                        Check(grid.Top>=Find(form,"recordTitle").Bottom && grid.Bottom<=totals.Top &&
                            grid.Width>=form.ClientSize.Width-12 && totals.Width==grid.Width,"fee grid placement "+grid.Bounds+" vs "+totals.Bounds);
                        Check(grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).All(c=>
                            grid.GetColumnDisplayRectangle(c.Index,true).Width==c.Width && c.Width>=TextRenderer.MeasureText(c.HeaderText,grid.ColumnHeadersDefaultCellStyle.Font).Width &&
                            totals.Columns[c.Index].Width==c.Width),"fee column header or total clipped at "+points);
                        Check(!grid.Columns["accountID"].Visible && !grid.ReadOnly && !grid.Columns["amount"].ReadOnly,"fee editing or account ID changed");
                    }
                    grid.CurrentCell=grid.Rows[0].Cells["amount"];
                    Check(grid.BeginEdit(true),"fee amount not editable");
                    ((TextBox)grid.EditingControl).Text="150";grid.EndEdit();
                    Check(totals.Columns[1].HeaderText=="175","fee total did not recalculate");
                    Capture(form,"fees");
                    save.GetType().GetMethod("PerformClick",Type.EmptyTypes).Invoke(save,null);
                    Check(data.Rows.Count==2 && data.Rows[0]["amount"].ToString()=="150" &&
                        data.Rows[1]["amount"].ToString()=="25.0000000002","fee save changed raw amounts");
                }
                catch(Exception ex){failure=ex;}
                finally {if(form.Visible) form.Close();}
            }));};
            form.ShowDialog();
            if(failure!=null)throw failure;
            Console.WriteLine("PASS modal fees, visible columns, aligned totals, editing and save");
        }
    }

    private static void CheckOtherGridDialogs()
    {
        var construct=typeof(DisplayRegression).GetMethod("RegisteredForm",Members);
        foreach(string name in new[]{"frmDailySalesPayment","frmSalesReturnTankDistribution","frm_Searsh"})
        using(var form=(Form)construct.Invoke(null,new object[]{product.GetType("Station_System.PL."+name)}))
        {
            SuppressLoad(form);
            form.ShowInTaskbar=false;form.Opacity=0;
            form.Load+=delegate {Apply(form);};
            Exception failure=null;
            form.Shown+=delegate {form.BeginInvoke(new Action(delegate {
                try
                {
                    var grid=Find(form,name=="frmDailySalesPayment"?"dgvCash":name=="frm_Searsh"?"dgv_Searsh":"gridReturnTanks");
                    var action=Find(form,name=="frmDailySalesPayment"?"btnSave":name=="frm_Searsh"?"btn_add":"btnSaveDistribution");
                    Rectangle records=grid.RectangleToScreen(grid.ClientRectangle);
                    Rectangle button=action.RectangleToScreen(action.ClientRectangle);
                    Rectangle screen=form.RectangleToScreen(form.ClientRectangle);
                    Check(grid.Visible && action.Visible && records.Height>40 && records.Bottom<=button.Top &&
                        screen.Contains(records) && screen.Contains(button),name+" dialog records and footer "+records+" / "+button+" in "+screen);
                    Check(Find(form,"recordTitle").Width==form.ClientSize.Width,name+" partial dialog title");
                }
                catch(Exception ex){failure=ex;}
                finally{form.Close();}
            }));};
            form.ShowDialog();
            if(failure!=null)throw failure;
            Console.WriteLine("PASS modal title, grid and footer "+name);
        }
    }
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr handle,int message,IntPtr key,IntPtr location);

    internal static void DragColumn(DataGridView grid,DataGridViewColumn column,int widthDelta)
    {
        var bounds=grid.GetColumnDisplayRectangle(column.Index,false);
        int x=grid.RightToLeft==RightToLeft.Yes?bounds.Left:bounds.Right-1;
        int end=grid.RightToLeft==RightToLeft.Yes?x-widthDelta:x+widthDelta;
        int y=grid.ColumnHeadersHeight/2;
        Func<int,IntPtr> location=px=>(IntPtr)((y<<16)|(px&0xffff));
        SendMessage(grid.Handle,0x0200,IntPtr.Zero,location(x));
        SendMessage(grid.Handle,0x0201,(IntPtr)1,location(x));
        SendMessage(grid.Handle,0x0200,(IntPtr)1,location(end));
        SendMessage(grid.Handle,0x0202,IntPtr.Zero,location(end));
        Application.DoEvents();
    }

    private static int[] PurchaseGridWidths(int formWidth, bool reference)
    {
        var data=new DataTable();
        foreach(string name in ("رقم الفاتورة|المورد|عملة الفاتورة|المادة|الكمية|سعر الشراء|قيمة الفاتورة|قيمة الاجور|اجمالي الفاتورة|المدفوع|المتبقي|"+
            "حساب دفع الفاتورة|حساب دفع الاجور|سعر البيع|طريقة حساب الاجور|الكمية السابقة|السعر السابق|ملاحظات|التاريخ|اجمالي الكمية|فارق السعر|فارق القيمة|EntryID|tankInvoiceQuantity").Split('|'))
            data.Columns.Add(name);
        var row=data.NewRow();row["المورد"]="شركة النفط اليمنية";row["ملاحظات"]="استلام المشتقات";row["التاريخ"]="31/12/2026";data.Rows.Add(row);
        var type=product.GetType("Station_System.PL.frmSpecialBuies");
        using(var form=(Form)typeof(DisplayRegression).GetMethod("RegisteredForm",Members).Invoke(null,new object[]{type}))
        {
            SuppressLoad(form);form.ShowInTaskbar=false;form.Opacity=0;
            var grid=(DataGridView)Find(form,"dgvPumps");
            // The other name uses the ordinary report Fill policy, providing the original widths at this DPI and font.
            if(reference)grid.Name="referencePurchases";
            grid.DataBindingComplete+=delegate {
                if(grid.Columns.Contains("tankInvoiceQuantity"))grid.Columns["tankInvoiceQuantity"].Visible=false;
            };
            grid.DataSource=data;Apply(form);form.Show();form.ClientSize=new Size(formWidth,720);Application.DoEvents();
            var widths=grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).Select(c=>c.Width).ToArray();
            if(reference)return widths;
            Check(grid.AllowUserToResizeColumns && !grid.AllowUserToResizeRows && grid.AutoSizeRowsMode==DataGridViewAutoSizeRowsMode.DisplayedCells &&
                grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).All(c=>c.Resizable==DataGridViewTriState.True && c.InheritedAutoSizeMode==DataGridViewAutoSizeColumnMode.None),
                "purchase column dividers or automatic row heights are unavailable");
            var date=grid.Columns["التاريخ"];
            Check(date.Width==date.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCellsExceptHeader,true) &&
                date.DefaultCellStyle.WrapMode==DataGridViewTriState.False,"purchase date is not exactly one full date wide");
            var supplier=grid.Columns["المورد"];
            DragColumn(grid,supplier,27);
            Check(supplier.Width==widths[supplier.Index]+27,"purchase column header drag did not widen its column: "+supplier.Width+" / "+widths[supplier.Index]);
            Check(grid.Columns["عملة الفاتورة"].Width==widths[2],"dragging the supplier resized its neighbor");
            // Shrink below a caption's default width and re-create the bound columns.
            int narrow=widths[0]/2;DragColumn(grid,grid.Columns[0],narrow-widths[0]);
            grid.DataSource=null;grid.DataSource=data.Copy();form.Width-=130;Application.DoEvents();Apply(form);Application.DoEvents();
            Check(grid.Columns[0].Width==narrow && grid.Columns["المورد"].Width==widths[1]+27 &&
                grid.Columns["ملاحظات"].Width==widths[17] && !grid.Columns["tankInvoiceQuantity"].Visible,
                "refresh, resize or restyling lost manual widths or compounded purchase defaults");
            Defaults(18);Apply(form);Application.DoEvents();
            date=grid.Columns["التاريخ"];
            Check(grid.Columns[0].Width==narrow && date.Width==date.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCellsExceptHeader,true),
                "a larger cell font lost the manual width or clipped the purchase date");
            Defaults(9);
            return widths;
        }
    }

    private static void CheckPurchaseGridWidths()
    {
        foreach(int viewport in new[]{1280,2600})
        {
            var original=PurchaseGridWidths(viewport,true);
            var actual=PurchaseGridWidths(viewport,false);
            var expected=(int[])original.Clone();
            expected[1]*=2;expected[17]*=2;expected[14]=(int)Math.Round(expected[14]*1.3,MidpointRounding.AwayFromZero);
            expected[10]=expected[8];expected[18]=actual[18]; // Date was checked against its native cell measurement.
            Check(expected.SequenceEqual(actual),"purchase widths at "+viewport+" expected "+string.Join(",",expected)+" actual "+string.Join(",",actual));
        }
        Console.WriteLine("PASS purchase grid default widths, exact date fit, manual column resizing and data refresh");
    }

    private static void PurchaseEntry()
    {
        var type=product.GetType("Station_System.PL.frmSpecialBuies");
        using(var form=(Form)typeof(DisplayRegression).GetMethod("RegisteredForm",Members).Invoke(null,new object[]{type}))
        {
            SuppressLoad(form);
            var keyFilter=type.GetField("cls_events",Members);
            keyFilter.SetValue(form,Activator.CreateInstance(keyFilter.FieldType));
            form.ShowInTaskbar=false;form.Opacity=0;Apply(form);form.Show();
            Func<string,TextBox> box=name=>(TextBox)Find(form,name);
            var price=box("txtBuyPrice");var qty=box("txtQuantity");var amount=box("txtMaterialAmount");
            Func<TextBox,decimal> exact=b=>(decimal)b.GetType().GetProperty("Value",Members).GetValue(b,null);
            Action<TextBox,string> typeText=(b,text)=>{
                Check(b.Focus() && !b.ReadOnly,"numeric field unavailable: "+b.Name);
                b.SelectAll();
                foreach(char ch in text)SendMessage(b.Handle,0x102,(IntPtr)ch,IntPtr.Zero);
            };
            price.Text="608.531234567";typeText(qty,"31");
            Check(exact(amount)==608.531234567m*31m,"quantity did not use the unrounded previous price");
            typeText(price,"611.234567");Check(exact(amount)==611.234567m*31,"price did not update the material amount");
            typeText(amount,"101");Check(exact(price)==101m/31m && exact(amount)==101,"inverse edit fed back into invoice amount");
            amount.Text="8285471.700000000200000000";
            Check(exact(price)==101m/31m && exact(amount)==8285471.7000000002m && amount.Text=="8285471.7","programmatic write ran the inverse formula or lost precision");
            qty.Focus();amount.Focus();Check(amount.Text=="8285471.7" && exact(amount)==8285471.7000000002m,"focus exposed projection digits");
            amount.KeyDown+=delegate(object sender,KeyEventArgs args){
                if(args.KeyCode==Keys.F8){amount.Text="150.56789";args.SuppressKeyPress=true;}
            };
            SendMessage(amount.Handle,0x0100,(IntPtr)Keys.F8,IntPtr.Zero);
            Check(exact(amount)==150.56789m && exact(price)==101m/31m,"a keyboard shortcut's programmatic assignment ran the inverse calculation");
            var places=AppDomain.CurrentDomain.GetAssemblies().Single(a=>a.GetName().Name=="dataAcess")
                .GetType("dataAcess.DisplayNumbers").GetProperty("Places");
            int initialPlaces=(int)places.GetValue(null,null);
            qty.Focus();
            try
            {
                places.SetValue(null,1,null);
                Check(amount.Text=="150.6" && exact(amount)==150.56789m && exact(price)==101m/31m,"an open invoice did not follow decimal preferences");
            }
            finally {places.SetValue(null,initialPlaces,null);}
            price.Text="8.000002";typeText(price,"8");
            Check(exact(price)==8m && exact(amount)==8m*31m,"replacing a rounded display with the same visible digit");
            foreach(float points in new[]{9f,18f,9f})
            {
                Defaults(points);Apply(form);
                foreach(int w in new[]{900,1450})
                {
                    form.ClientSize=new Size(w,800);Application.DoEvents();
                    Func<string,Control> field=name=>Find(form,name).Parent;
                    Func<Control,Rectangle> rect=c=>c.RectangleToScreen(c.ClientRectangle);
                    Func<Control,int> caption=c=>(int)c.GetType().GetProperty("LabelWidth").GetValue(c,null);
                    var number=field("txtInvoiceNumber");var supplier=field("cmbMored");var date=field("dtp");
                    Check(rect(number).Right==rect(supplier).Right && number.Width==supplier.Width && caption(number)==caption(supplier) &&
                        caption(date)==caption(number) && Math.Abs(rect(date).Top-rect(number).Top)<=1 && rect(date).Right<rect(number).Left,"invoice top row "+w+"/"+points);
                    var notes=field("txtNote");var account=field("cmbAjoorAccount");var period=field("cmbShow");
                    Check(Math.Abs(rect(notes).Top-rect(account).Top)<=1 && Math.Abs(rect(notes).Bottom-rect(period).Bottom)<=1 &&
                        rect(account).Right<rect(notes).Left && caption(notes)==caption(supplier),"purchase memo and fee rows "+w+"/"+points);
                    var feeEditor=Find(form,"txtAjoor");var feeAction=Find(form,"buttonX1");
                    var actions=Find(form,"voucherActions");var actionRow=actions.Controls.Cast<Control>().Single();
                    Func<Control,Rectangle> outerRect=c=>new Rectangle(c.Parent.PointToScreen(c.Location),c.Size);
                    var feeField=rect(feeEditor.Parent);var totalField=rect(amount.Parent);var currencyField=rect(field("cmbCurrencies"));
                    var feeBounds=outerRect(feeEditor);var feeActionBounds=outerRect(feeAction);
                    var totalBounds=outerRect(amount);var totalCaption=outerRect(Find(form,"label1"));var currencyCaption=outerRect(Find(form,"label3"));
                    Check(feeField.Left==totalField.Left && feeField.Width==totalField.Width && ((TextBox)feeEditor).BorderStyle==amount.BorderStyle,
                        "purchase fee field framing matches the total field "+w+"/"+points+" "+feeField+" vs "+totalField);
                    Check(feeBounds.Left==totalBounds.Left && feeBounds.Width==totalBounds.Width && feeField.Top>=totalField.Bottom,
                        "purchase fee editor width matches the total editor "+w+"/"+points+" "+feeBounds+" vs "+totalBounds);
                    Check(feeField.Top==currencyField.Top && feeField.Height==currencyField.Height,
                        "purchase fees and currency use the same visible row "+w+"/"+points+" "+feeField+" vs "+currencyField);
                    Check(feeAction.Parent==feeEditor.Parent && feeActionBounds.Left==totalCaption.Left && feeActionBounds.Width==totalCaption.Width &&
                        feeActionBounds.Left>=feeBounds.Right && feeActionBounds.Top==feeField.Top+1 && feeActionBounds.Bottom==feeField.Bottom-1 &&
                        feeActionBounds.Top==currencyCaption.Top && feeActionBounds.Height==currencyCaption.Height,
                        "purchase fee action matches the total caption width and currency caption height "+w+"/"+points+" "+feeActionBounds+" vs "+totalCaption+" and "+currencyCaption);
                    Check(feeAction.Font.FontFamily.Name==feeEditor.Font.FontFamily.Name &&
                        Math.Abs(feeAction.Font.SizeInPoints-feeEditor.Font.SizeInPoints)<.001f && feeAction.Font.Style==feeEditor.Font.Style,
                        "purchase fee action matches the editor font "+w+"/"+points);
                    // Measure the whole action canvas, including the part beyond the viewport when it scrolls.
                    var commands=actionRow.Controls.Cast<Control>().Where(c=>c.Visible).ToArray();
                    Check(!actions.Contains(feeAction) && commands.Length>1 && commands.All(c=>c.Top==0) &&
                        actionRow.Width>=actions.ClientSize.Width && commands.Min(c=>c.Left)==0 && commands.Max(c=>c.Right)==actionRow.ClientSize.Width,
                        "remaining purchase actions fill one row "+w+"/"+points+" ("+commands.Length+" actions, "+actionRow.Width+"/"+actions.ClientSize.Width+")");
                    var gross=field("txtPerviousBuyPrice");var net=field("txtPreviousNetPrice");
                    int minimum=(int)Math.Round(5*form.DeviceDpi/192d,MidpointRounding.AwayFromZero);
                    Check(rect(net).Left==rect(gross).Left && rect(net).Top-rect(gross).Bottom==minimum && net.Width==gross.Width,"historical price fields and minimum vertical spacing");
                    if (w==1450)
                    {
                        var current=product.GetType("Station_System.PetroXDisplay").GetProperty("Current",Members).GetValue(null,null);
                        var prefs=current.GetType().GetMethod("Clone").Invoke(current,null);
                        foreach (string kind in new[]{"TextBox","ComboBox","DateTime","Label"})
                        {
                            var style=prefs.GetType().GetProperty(kind).GetValue(prefs,null);
                            style.GetType().GetProperty("MarginTop").SetValue(style,3,null);
                            style.GetType().GetProperty("MarginBottom").SetValue(style,5,null);
                        }
                        typeof(DisplayRegression).GetMethod("Current",Members).Invoke(null,new[]{prefs});
                        Apply(form);Application.DoEvents();
                        Check(rect(net).Top-rect(gross).Bottom==minimum+gross.Margin.Bottom+net.Margin.Top && gross.Margin.Bottom>0 && net.Margin.Top>0,
                            "display margins did not add to the fixed row spacing: "+(rect(net).Top-rect(gross).Bottom)+" vs "+minimum+"+"+gross.Margin.Bottom+"+"+net.Margin.Top);
                        Defaults(points);Apply(form);Application.DoEvents();
                    }
                    if(points==9 && w==1450)Capture(Find(form,"recordFormSurface"),"purchase-entry");
                }
            }
            Console.WriteLine("PASS purchase editor direction, programmatic focus writes, precise values and invoice layout");
        }
    }

    private static void PurchaseFooter()
    {
        var type = product.GetType("Station_System.PL.frmSpecialBuies", true);
        using (var form = (Form)typeof(DisplayRegression).GetMethod("RegisteredForm", Members).Invoke(null, new object[] { type }))
        {
            SuppressLoad(form);
            form.ShowInTaskbar = false;
            form.Opacity = 0;
            Apply(form);
            form.Show();
            var mode = (ComboBox)Find(form, "cmbShow");
            var date = (DateTimePicker)Find(form, "dtp_show");
            var memo = (TextBox)Find(form, "txtNote");
            var feeAccount = Find(form, "cmbAjoorAccount").Parent;
            var invoiceAccount = Find(form, "cmbInvoiceAccount").Parent;
            mode.DataSource = null;
            mode.Items.Clear();
            mode.DisplayMember = "";
            mode.ValueMember = "";
            mode.Items.AddRange(new object[] { "عرض حسب تاريخ", "عرض كافة السجلات" });
            mode.SelectedIndex = 0;
            date.Value = new DateTime(2026, 12, 5);
            Func<Control, Rectangle> rect = c => c.RectangleToScreen(c.ClientRectangle);
            foreach (float points in new[] { 9f, 18f, 9f })
            foreach (int width in new[] { 900, 1450 })
            {
                Defaults(points);
                form.ClientSize = new Size(width, 800);
                Apply(form);
                Application.DoEvents();
                string context = width + "/" + points;
                var notes = rect(memo.Parent);
                var fees = rect(feeAccount);
                var filter = rect(mode.Parent);
                var modeBounds = rect(mode);
                var dateBounds = rect(date);
                Check(Math.Abs(notes.Top - fees.Top) <= 1 && Math.Abs(notes.Bottom - filter.Bottom) <= 1 &&
                    Math.Abs(notes.Right - rect(invoiceAccount).Right) <= 1 && notes.Left > fees.Right &&
                    memo.Multiline && rect(memo).Height > fees.Height,
                    "purchase notes fill both rows alongside the fee account and filter " + context);
                Check(Math.Abs(filter.Right - fees.Right) <= 1 && filter.Top >= fees.Bottom &&
                    dateBounds.Right < modeBounds.Left && Math.Abs(dateBounds.Top + dateBounds.Bottom - modeBounds.Top - modeBounds.Bottom) <= 2,
                    "purchase date and mode align beneath the fee account " + context + " " + fees + " " + filter + " " + dateBounds + " " + modeBounds);
                mode.SelectedIndex = 1;
                Check(rect(mode.Parent) == filter && rect(date) == dateBounds && date.Value.Date == new DateTime(2026, 12, 5),
                    "purchase filter geometry and date are stable between display modes " + context);
                mode.SelectedIndex = 0;
                if (width == 1450 && points == 9)
                    Capture(Find(form, "recordFormSurface"), "purchase-footer");
            }
        }
        Console.WriteLine("PASS purchase footer at two viewport widths and two font sizes");
    }

    private static void NoteCaption(string formName,string noteName,string precedingName)
    {
        using(var form=(Form)typeof(DisplayRegression).GetMethod("DesignerForm",Members).Invoke(null,new object[]{formName}))
        {
            SuppressLoad(form);form.ShowInTaskbar=false;form.Opacity=0;
            Apply(form);form.Show();form.ClientSize=new Size(1350,800);Application.DoEvents();
            var note=Find(form,noteName).Parent;var preceding=Find(form,precedingName).Parent;
            Func<Control,int> width=c=>(int)c.GetType().GetProperty("LabelWidth",Members).GetValue(c,null);
            Check(width(note)==width(preceding) && width(note)>0,formName+" "+noteName+" caption differs from "+precedingName);
        }
    }

    private static void PurchaseAccountSelections()
    {
        var type=product.GetType("Station_System.PL.frmSpecialBuies");
        using(var form=(Form)typeof(DisplayRegression).GetMethod("RegisteredForm",Members).Invoke(null,new object[]{type}))
        {
            SuppressLoad(form);
            form.ShowInTaskbar=false;form.Opacity=0;
            var invoice=(ComboBox)Find(form,"cmbInvoiceAccount");
            var fees=(ComboBox)Find(form,"cmbAjoorAccount");
            var accounts=new DataTable();accounts.Columns.Add("id");accounts.Columns.Add("accountName");
            accounts.Rows.Add("1","الصندوق الرئيسي");accounts.Rows.Add("2","شركة الثقة للصرافة");
            foreach(var box in new[]{invoice,fees})
            {
                box.DataSource=accounts.Copy();box.DisplayMember="accountName";box.ValueMember="id";
                box.AutoCompleteMode=AutoCompleteMode.Append;box.AutoCompleteSource=AutoCompleteSource.ListItems;
            }
            fees.SelectedIndex=1;
            Apply(form);form.Show();Application.DoEvents();
            Check(invoice.Text=="الصندوق الرئيسي" && fees.Text=="شركة الثقة للصرافة" &&
                invoice.SelectionLength==0 && fees.SelectionLength==0,"opening prefilled purchase accounts highlighted their text");
            foreach(var box in new[]{invoice,fees})
            {
                box.Enabled=true;
                Check(box.DropDownStyle==ComboBoxStyle.DropDown && box.Focus() && box.SelectionLength==0,
                    "purchase account stopped being editable or selected its text on focus");
            }
            fees.SelectedValue="1";Application.DoEvents();
            Check(fees.Text==invoice.Text && fees.SelectionLength==0,"refreshing the selected account highlighted its text");
        }
    }

    private static void EditableComboInput()
    {
        using(var form=new Form{ShowInTaskbar=false,Opacity=0})
        using(var panel=new Panel{Dock=DockStyle.Fill})
        using(var box=new ComboBox{Width=200})
        {
            form.Controls.Add(panel);Apply(form);form.Show();Application.DoEvents();
            // Populate a late-added editor, then replace its native handle as the real layouts do.
            box.Items.AddRange(new[]{"First account","Second account"});box.SelectedIndex=0;panel.Controls.Add(box);
            typeof(Control).GetMethod("RecreateHandle",Members).Invoke(box,null);
            box.Focus();Application.DoEvents();
            Check(box.Text=="First account" && box.SelectionLength==0,"late-added combo or recreated handle selected text");
            IntPtr edit=(IntPtr)product.GetType("Station_System.PetroXCompactFields").GetMethod("GetComboEditHandle",Members)
                .Invoke(null,new object[]{box});
            box.DroppedDown=true;
            SendMessage(edit,0x0100,(IntPtr)Keys.Down,IntPtr.Zero);
            box.DroppedDown=false;Application.DoEvents();
            Check(box.SelectedIndex==1 && box.Text=="Second account" && box.SelectionLength==0,
                "choosing from the list changed the value or highlighted its text");

            // Use the native edit's character positions so the drag is independent of font and DPI.
            IntPtr start=SendMessage(edit,0x00D6,(IntPtr)2,IntPtr.Zero);
            IntPtr end=SendMessage(edit,0x00D6,(IntPtr)6,IntPtr.Zero);
            SendMessage(edit,0x0201,(IntPtr)1,start);
            SendMessage(edit,0x0200,(IntPtr)1,end);
            SendMessage(edit,0x0202,IntPtr.Zero,end);Application.DoEvents();
            Check(box.SelectedText=="cond","manual drag was lost: "+box.SelectedText);
            SendMessage(edit,0x0102,(IntPtr)1,IntPtr.Zero);Application.DoEvents(); // Ctrl+A
            Check(box.SelectedText=="Second account","manual select-all was lost");
            SendMessage(edit,0x0102,(IntPtr)'س',IntPtr.Zero);
            Check(box.Text=="س" && box.SelectionLength==0,"typing over a manual selection produced "+box.Text+
                " with selection length "+box.SelectionLength);
            box.DropDownStyle=ComboBoxStyle.DropDownList;box.SelectedIndex=0;
            Check(box.DropDownStyle==ComboBoxStyle.DropDownList && box.Text=="First account","list-only selection changed");
        }
        Console.WriteLine("PASS editable combo defaults, focus, rebinding, drop-down choice, manual drag, Ctrl+A and typing");
    }
    private static void ClickClose(SuperTabControl tabs,SuperTabItem target)
    {
        // Click the existing glyph as it is actually painted by the tab skin.
        var bounds=target.Bounds;
        var glyph=(Bitmap)tabs.TabCloseButtonNormal;
        var center=Point.Empty;
        int best=int.MaxValue;
        using(var strip=new Bitmap(tabs.TabStrip.Width,tabs.TabStrip.Height))
        {
            tabs.TabStrip.DrawToBitmap(strip,new Rectangle(Point.Empty,strip.Size));
            for(int y=Math.Max(0,bounds.Top); y<=Math.Min(strip.Height,bounds.Bottom)-glyph.Height; y++)
            for(int x=Math.Max(0,bounds.Left); x<=Math.Min(strip.Width,bounds.Right)-glyph.Width; x++)
            {
                int error=0;
                for(int gy=0;gy<glyph.Height;gy++)
                for(int gx=0;gx<glyph.Width;gx++)
                {
                    var ink=glyph.GetPixel(gx,gy);
                    if(ink.A<240)continue;
                    var pixel=strip.GetPixel(x+gx,y+gy);
                    error+=Math.Abs(pixel.R-ink.R)+Math.Abs(pixel.G-ink.G)+Math.Abs(pixel.B-ink.B);
                }
                if(error<best){best=error;center=new Point(x+glyph.Width/2,y+glyph.Height/2);}
            }
        }
        Check(best<120,"existing close glyph not visible inside "+target.Text+" (pixel error "+best+")");
        var point=new IntPtr(center.Y*65536+center.X);
        SendMessage(tabs.TabStrip.Handle,0x200,IntPtr.Zero,point);
        SendMessage(tabs.TabStrip.Handle,0x201,new IntPtr(1),point);
        SendMessage(tabs.TabStrip.Handle,0x202,IntPtr.Zero,point);
        Application.DoEvents();
    }

    private static IEnumerable<ToolStripMenuItem> Submenus(ToolStripMenuItem parent)
    {
        foreach(var item in parent.DropDownItems.OfType<ToolStripMenuItem>())
        {
            yield return item;
            foreach(var child in Submenus(item)) yield return child;
        }
    }

    private static void ShellMenu()
    {
        using(var shell=(Form)typeof(DisplayRegression).GetMethod("DesignerForm",Members).Invoke(null,new object[]{"frm_container"}))
        {
            var type=shell.GetType();
            SuppressLoad(shell);
            ((Timer)type.GetField("timer1",Members).GetValue(shell)).Stop();
            type.GetMethod("InitializeAccountConfigurationMenus",Members).Invoke(shell,null);
            shell.Opacity=0;shell.ShowInTaskbar=false;Apply(shell);shell.Show();Application.DoEvents();
            var menu=(MenuStrip)type.GetField("menuStrip2",Members).GetValue(shell);
            var all=menu.Items.OfType<ToolStripMenuItem>().SelectMany(Submenus).ToDictionary(item=>item.Name);
            var icons=(IDictionary)product.GetType("Station_System.PL.SubmenuIcons").GetField("commands",Members).GetValue(null);
            foreach(var item in all.Values)
            {
                Check(icons.Contains(item.Name),"no icon for "+item.Name);
                var bmp=item.Image as Bitmap;
                Check(bmp!=null && bmp.Width==Math.Max(16,(int)Math.Round(22*shell.DeviceDpi/96d)) && bmp.Width==bmp.Height && item.ImageScaling==ToolStripItemImageScaling.None,"wrong icon size for "+item.Name+" bitmap "+(bmp==null?"null":bmp.Size.ToString())+" slot "+item.Owner.ImageScalingSize);
                Check(Enumerable.Range(0,bmp.Width).Any(x=>Enumerable.Range(0,bmp.Height).Any(y=>bmp.GetPixel(x,y).A>200)),"empty icon for "+item.Name);
            }
            var renamed=new Dictionary<string,string>{
                {"شاشةالمبيعات3ToolStripMenuItem","فاتورة المبيعات اليومية"},
                {"فاتورةشراءمشتقاتنفطيةToolStripMenuItem","فاتورة المشتريات"},
                {"فاتورةالمشترياتوالتوريدToolStripMenuItem","فاتورة المشتريات بدون اجور"},
                {"dashboardItemsToolStripMenuItem","تهيئة عناصر الإحصائية"},
                {"dashboardPermissionsToolStripMenuItem","صلاحيات الإحصائية"},
                {"اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem","تغيير سعر البيع للمواد"},
                {"رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem","الارصدة الافتتاحية للمواد"},
                {"العملياتاليوميةToolStripMenuItem","فاتورة بيع لمضخة واحدة"},
                {"تهيئةنظامالمحطاتToolStripMenuItem","تهيئة المواد والمضخات والعمال"}
            };
            var hidden=new[]{
                "فاتورةتوريدمشتقاتنفطيةToolStripMenuItem",
                "ادارةالفروعToolStripMenuItem",
                "مخططالاحصائياتلحركةالحساباتToolStripMenuItem",
                "sQLQUERYToolStripMenuItem"
            };
            var searchable=type.GetMethod("CreateSearchableScreenNames",Members).Invoke(null,null);
            var find=product.GetType("Station_System.PL.PetroXScreenSearch").GetMethod("Find",Members);
            Func<string,ToolStripMenuItem[]> results=q=>((IEnumerable)find.Invoke(null,new object[]{menu,searchable,q})).Cast<object>()
                .Select(command=>(ToolStripMenuItem)command.GetType().GetProperty("Item").GetValue(command,null)).ToArray();
            foreach(var pair in renamed)
                Check(all[pair.Key].Available && all[pair.Key].Text==pair.Value && results(pair.Value).Contains(all[pair.Key]),"menu/search route "+pair.Key);
            var setup=type.GetField("ts9",Members).GetValue(shell);
            Check(ReferenceEquals(all["dashboardItemsToolStripMenuItem"].OwnerItem,setup) &&
                ReferenceEquals(all["dashboardPermissionsToolStripMenuItem"].OwnerItem,setup),"dashboard commands belong to setup");
            Check(ReferenceEquals(all["فاتورةالمشترياتوالتوريدToolStripMenuItem"].OwnerItem,
                all["فاتورةشراءمشتقاتنفطيةToolStripMenuItem"].OwnerItem),"both purchase invoices belong to the station menu");
            foreach(var name in hidden)
                Check(!all[name].Available && !results(all[name].Text).Contains(all[name]),"hidden entry or search result "+name);
            var search=Find(shell,"petroxScreenSearch");
            var panel=search.Parent;
            var hint=search.Controls.OfType<Label>().Single();
            var icon=panel.Controls.OfType<PictureBox>().Single();
            menu.Focus();Application.DoEvents();
            using(var bmp=new Bitmap(panel.Width,panel.Height))
            {
                panel.DrawToBitmap(bmp,panel.ClientRectangle);
                Check(bmp.GetPixel(0,0).ToArgb()==panel.Parent.BackColor.ToArgb() &&
                    bmp.GetPixel(6,panel.Height/2).ToArgb()==Color.White.ToArgb(),"rounded search exterior and interior");
            }
            Check(search.BackColor==Color.White && search.ForeColor.GetBrightness()<.5f && hint.Visible && hint.ForeColor.GetBrightness()<.6f &&
                icon.BackColor==Color.White,"readable search hint, icon and text");
            using(var bmp=new Bitmap(panel.Width,panel.Height))
            {
                panel.DrawToBitmap(bmp,panel.ClientRectangle);
                int ink=0;
                for(int y=search.Top;y<search.Bottom;y++) for(int x=search.Left;x<search.Right;x++)
                    if(bmp.GetPixel(x,y).GetBrightness()<.75f)ink++;
                Check(ink>15,"empty search paints the Arabic hint inside the field");
            }
            Capture(panel,"screen-search");
            search.Focus();search.Text="كشف";Application.DoEvents();
            Check(!hint.Visible && search.Text=="كشف" && search.BackColor==Color.White,"typing in the white search editor");
            search.Text="";menu.Focus();Application.DoEvents();
            var station=(ToolStripMenuItem)all["شاشةالمبيعات3ToolStripMenuItem"].OwnerItem;
            station.ShowDropDown();Application.DoEvents();
            Capture(station.DropDown,"station-menu");
            station.HideDropDown();
            Console.WriteLine("PASS "+all.Count+" submenu icons, "+renamed.Count+" available screen/search routes and "+hidden.Length+" hidden commands");
        }
    }

    private static void SingleStatement()
    {
        var type=typeof(dataAcess.forms.frmAccountsReports);
        using(var form=(Form)typeof(DisplayRegression).GetMethod("DesignerType",Members).Invoke(null,new object[]{type}))
        {
            SuppressLoad(form);
            var tabs=(SuperTabControl)Find(form,"superTabControl1");
            var branch=(ComboBox)Find(form,"cmbBranch1");
            var search=(TextBox)Find(form,"txtAccountName");
            foreach(var pair in new[]{new {Control=(Control)tabs,Event="SelectedTabChanged",Handler="superTabControl1_SelectedTabChanged"},
                new {Control=(Control)branch,Event="SelectedIndexChanged",Handler="cmbBranch1_SelectedIndexChanged"},
                new {Control=(Control)search,Event="Enter",Handler="txtAccountName_Enter"}})
            {
                var evt=pair.Control.GetType().GetEvent(pair.Event);
                evt.RemoveEventHandler(pair.Control,Delegate.CreateDelegate(evt.EventHandlerType,form,type.GetMethod(pair.Handler,Members)));
            }
            form.WindowState=FormWindowState.Normal;form.ClientSize=new Size(1280,720);
            form.Opacity=0;form.ShowInTaskbar=false;Apply(form);form.Show();
            tabs.SelectedTabIndex=1;Application.DoEvents();
            var doc=(ComboBox)Find(form,"cmbDoc");
            var period=(ComboBox)Find(form,"cmbShowType2");
            var currency=(ComboBox)Find(form,"cmbCurrency2");
            var list=(ListBox)Find(form,"lbxAccounts");
            var stocktakes=new DataTable();
            var bind=type.GetMethod("BindDocumentTypes",Members);
            bind.Invoke(form,new object[]{stocktakes});
            string[] expected={"قبض عملاء","صرف عملاء","قيد بسيط","قيد مزدوج","رصيد افتتاحي","شراء العملات","بيع العملات",
                "شراء عملة","بيع عملة","عمليات البيع اليومية","فاتورة مرتجع مبيعات","فاتورة مشتريات مشتقات","فاتورة مشتريات",
                "فاتورة توريد مشتقات","تسوية المخزون","فارق تغيير اسعار البيع","رصيد افتتاحي مشتقات نفطية","جرد الصندوق"};
            Check(doc.Text=="<كافة المستندات>" && (string)doc.SelectedValue=="" &&
                doc.Items.Cast<DataRowView>().Skip(1).Select(i=>(string)i["theValue"]).SequenceEqual(expected),"ledger document types");
            stocktakes.Columns.Add("DocType");
            foreach(string name in new[]{"جرد 'الصندوق'","جرد 'الصندوق'","قبض عملاء"})stocktakes.Rows.Add(name);
            bind.Invoke(form,new object[]{stocktakes});
            Check(doc.Items.Count==expected.Length+1,"distinct installed stocktake types");
            Action<ListControl,string[][]> values=(control,rows)=>{
                var table=new DataTable();table.Columns.Add("key");table.Columns.Add("caption");
                foreach(var row in rows)table.Rows.Add(row);
                control.DisplayMember="caption";control.ValueMember="key";control.DataSource=table;
            };
            values(period,new[]{new[]{"vewMain2.theDate<=","حتى يوم"},new[]{"vewMain2.theDate=","خلال يوم"},new[]{"between","خلال الفترة من"}});
            values(currency,new[]{new[]{"0","<إجمالي كافة العملات>"},new[]{"20","<تفصيلي كافة العملات>"},new[]{"2","ريال"}});
            values(branch,new[]{new[]{"0","<كافة الفروع>"}});
            values(list,new[]{new[]{"4","الصندوق الرئيسي"},new[]{"5","التزامات الوكلاء"},new[]{"6","حقوق الوكلاء"},new[]{"7","مخصص إهلاك المباني"},
                new[]{"8","مخصص إهلاك الأثاث والتجهيزات"},new[]{"9","مرتبات وأجور"}});
            var detail=(CheckBox)Find(form,"chkWithDetials");
            doc.SelectedValue="جرد 'الصندوق'";currency.SelectedIndex=2;detail.Checked=true;
            string where=(string)type.GetMethod("getShowType2",Members).Invoke(form,null);
            string detailed=(string)type.GetMethod("getStringReport").Invoke(form,null);
            Check(doc.Enabled && where.Contains("docType=N'جرد ''الصندوق'''") && detailed.Contains("@DocType nvarchar(50) = N'جرد ''الصندوق'''") &&
                detailed.Contains("@CurrencyID bigint = 2;"),"selected document in aggregate and detailed queries");
            doc.SelectedIndex=0;currency.SelectedIndex=1;
            where=(string)type.GetMethod("getShowType2",Members).Invoke(form,null);
            detailed=(string)type.GetMethod("getStringReport").Invoke(form,null);
            Check(!where.Contains("docType") && detailed.Contains("@DocType nvarchar(50) = NULL;") && detailed.Contains("@CurrencyID bigint = null;"),
                "switching to all documents and currencies clears both filters");
            detail.Checked=false;
            foreach(int width in new[]{1280,850})
            foreach(int periodIndex in new[]{2,0})
            {
                form.ClientSize=new Size(width,700);period.SelectedIndex=periodIndex;Application.DoEvents();
                var board=doc.Parent.Parent;
                var periodSlot=Find(form,"period_cmbShowType2").Parent;
                var options=new[]{"chkWithDetials","chkWithoutBackAmount","chkInvoiceDetails","btnEditDoc2"}.Select(n=>Find(form,n).Parent).ToArray();
                var buttons=new[]{"btnRefresh2","btnPrintAll2","btnPrintOne2","btnEditDoc","buttonX6"}.Select(n=>Find(form,n).Parent).ToArray();
                Check(doc.Parent.Left==search.Parent.Left && doc.Parent.Width==search.Parent.Width && doc.Parent.Width==list.Width &&
                    doc.Parent.Width>165 && doc.Parent.Bottom<=search.Parent.Top && search.Parent.Bottom<=list.Parent.Top,"full-width account fields "+width);
                Check(currency.Parent.Top==doc.Parent.Top && branch.Parent.Top==search.Parent.Top && branch.Parent.Bounds.Width==currency.Parent.Width &&
                    branch.Parent.Left>list.Parent.Right,"parallel document/currency and search/branch rows");
                Check(periodSlot.Top==list.Parent.Top && periodSlot.Left>=list.Parent.Right && periodSlot.Right<=board.Width &&
                    options[0].Top==options[1].Top && options[0].Left>=options[1].Right && options[0].Top>=periodSlot.Bottom &&
                    options[2].Top==options[3].Top && options[2].Left>=options[3].Right && options[2].Top>=options[0].Bottom &&
                    list.Parent.Bottom==options[3].Bottom,"period, options and matching beside accounts "+width);
                Check(buttons.All(b=>b.Top==buttons[0].Top && b.Top>=list.Parent.Bottom) &&
                    buttons.Zip(buttons.Skip(1),(a,b)=>a.Left>=b.Right).All(ok=>ok),"single RTL footer row "+width+" "+string.Join(" ",buttons.Select(b=>b.Bounds)));
                Check(periodSlot.ClientRectangle.Contains(period.Parent.Bounds) && period.Parent.ClientRectangle.Contains(period.Bounds) &&
                    Find(form,"dtpTo_2").Visible==(periodIndex==2),"period selector and native dates inside their measured row");
                if(periodIndex==2 && width==1280)Capture(tabs,"statement-single");
            }
            var prefs=typeof(DisplayRegression).GetMethod("Defaults",Members).Invoke(null,null);
            foreach(var pair in new[]{new {Name="ComboBox",Left=7,Right=5},new {Name="TextBox",Left=2,Right=11}})
            {
                var style=prefs.GetType().GetProperty(pair.Name).GetValue(prefs,null);
                style.GetType().GetProperty("MarginLeft").SetValue(style,pair.Left,null);
                style.GetType().GetProperty("MarginRight").SetValue(style,pair.Right,null);
            }
            typeof(DisplayRegression).GetMethod("Current",Members).Invoke(null,new[]{prefs});Apply(form);Application.DoEvents();
            var pin=Find(form,"pin_txtAccountName");
            Check(doc.Left==pin.Left && doc.Left==list.Left && doc.Right==search.Right && doc.Right==list.Right,
                "document, pinned account search and list align with custom horizontal margins "+doc.Bounds+" "+pin.Bounds+" "+search.Bounds+" "+list.Bounds);
            Defaults(9);Apply(form);
            tabs.SelectedTabIndex=0;Application.DoEvents();Check(!doc.Parent.Parent.Contains(branch),"branch returned to all accounts");
            tabs.SelectedTabIndex=1;Application.DoEvents();Check(doc.Parent.Parent.Contains(branch),"branch returned to single account");
            Console.WriteLine("PASS single-account geometry, 18 posting names, filter selection/reset and branch sharing");
        }
    }

    private static void TrialBalanceHeaders()
    {
        var assembly=typeof(dataAcess.Presentation.RecordGridHeader).Assembly;
        foreach(var type in new[]{assembly.GetType("dataAcess.forms.frm_TrialBalance"),product.GetType("Station_System.PL.frm_TrialBalance")})
        using(var report=(Form)typeof(DisplayRegression).GetMethod("DesignerType",Members).Invoke(null,new object[]{type}))
        using(var host=new Form {ClientSize=new Size(800,220),RightToLeft=RightToLeft.Yes,Opacity=0,ShowInTaskbar=false})
        {
            var grid=(DataGridView)Find(report,type.Assembly==assembly?"dgv":"dgv_currency");
            host.Controls.Add(grid);grid.Dock=DockStyle.Fill;grid.RowHeadersVisible=false;
            for(int i=0;i<8;i++)grid.Columns.Add("c"+i,i%2==0?"مدين":"دائن");
            Apply(host);host.Show();Application.DoEvents();
            grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight=54;
            foreach(bool visible in new[]{true,false})
            {
                grid.Columns[1].Visible=visible;Application.DoEvents();
                var cell=grid.GetCellDisplayRectangle(0,-1,true);
                using(var bmp=new Bitmap(grid.Width,grid.Height))
                {
                    grid.DrawToBitmap(bmp,new Rectangle(Point.Empty,bmp.Size));
                    int middle=cell.Top+cell.Height/2;
                    Check(bmp.GetPixel(cell.Left+4,middle).ToArgb()==Color.FromArgb(183,203,237).ToArgb() &&
                        bmp.GetPixel(cell.Left+4,middle+3).ToArgb()==Color.FromArgb(212,229,255).ToArgb(),
                        type.FullName+" missing styled debit or credit header after visibility change");
                    if(visible)
                    {
                        var credit=grid.GetCellDisplayRectangle(1,-1,true);
                        int divider=Math.Max(credit.Left,cell.Left);
                        Check(bmp.GetPixel(divider,cell.Top+3).ToArgb()==Color.FromArgb(212,229,255).ToArgb() &&
                            bmp.GetPixel(divider,middle+3).ToArgb()==Color.FromArgb(183,203,237).ToArgb(),"group title did not span both amount columns");
                    }
                }
            }
        }
        Console.WriteLine("PASS grouped trial balance headers on both forms, including a hidden credit column");
    }

    private static void MenuAndSettings()
    {
        var construct=typeof(DisplayRegression).GetMethod("RegisteredForm",Members);
        using(var shell=new Form{IsMdiContainer=true,RightToLeft=RightToLeft.Yes,ClientSize=new Size(1280,720),Opacity=0,ShowInTaskbar=false})
        using(var tabs=new special_layout.CustomTabControl())
        using(var settings=(Form)construct.Invoke(null,new object[]{product.GetType("Station_System.PL.frm_BasicSystemSettings")}))
        using(var pumps=(Form)construct.Invoke(null,new object[]{product.GetType("Station_System.PL.frmPumps")}))
        {
            SuppressLoad(settings);SuppressLoad(pumps);
            shell.Controls.Add(tabs);shell.Show();
            var permanent=tabs.AddPermanentTab("الإحصائية",new Panel());
            Apply(settings);tabs.addNewTab(shell,"التهيئة الأساسية للنظام",settings);
            var settingsTab=tabs.SelectedTab;
            foreach (var combo in Find(settings,"settingsFields").Controls.Cast<Control>().SelectMany(c=>c.Controls.OfType<ComboBox>()))
            {
                Check(settings.Controls.Find("pin_"+combo.Name,true).Length==1,"missing settings account pin "+combo.Name);
                var options=new DataTable();options.Columns.Add("Number");options.Columns.Add("Display");
                if(combo.Name=="cmbCashParentAccountNumber")options.Rows.Add("1211","1211 — الصناديق");
                if(combo.Name=="cmbBankParentAccountNumber")options.Rows.Add("1212","1212 — البنوك");
                options.Rows.Add("","— بدون تحديد —");
                combo.DataSource=options;
            }
            var style=product.GetType("Station_System.RecordTabStyle");
            style.GetMethod("Apply",Members).Invoke(null,new object[]{tabs});
            foreach(float font in new[]{9f,18f,9f})
            {
                Defaults(font);Apply(settings);
                foreach(int width in new[]{1280,900})
                {
                    shell.ClientSize=new Size(width,720);Application.DoEvents();
                    var group=Find(settings,"settingsFields");
                    var fields=group.Controls.Cast<Control>().GroupBy(c=>c.Left).ToArray();
                    Check(fields.Length==2 && fields.All(col=>col.Count()==10),"settings grid must have ten pairs");
                    var lastRows=group.Controls.Cast<Control>().GroupBy(c=>c.Top).OrderBy(row=>row.Key).Skip(8)
                        .SelectMany(row=>row.OrderByDescending(c=>c.Left)).Select(c=>c.Controls.OfType<ComboBox>().Single().AccessibleName);
                    Check(lastRows.SequenceEqual(new[]{"حساب فوارق شراء العملاء","حساب فوارق بيع العملاء",
                        "حساب فوارق تبديل العملات","حساب فوارق المشتريات"}),"order of the two difference-account rows");
                    foreach(var col in fields)
                    {
                        var sizes=col.Select(f=>f.Size).Distinct().ToArray();
                        var captions=col.Select(f=>(int)f.GetType().GetProperty("LabelWidth").GetValue(f,null)).Distinct().ToArray();
                        var preferred=col.Max(f=>(int)f.GetType().BaseType.GetProperty("PreferredLabelWidth",Members).GetValue(f,null));
                        Check(sizes.Length==1 && captions.Length==1 && captions[0]==preferred && col.All(f=>group.ClientRectangle.Contains(f.Bounds)),"settings alignment "+font+"/"+width);
                    }
                    if(font==9 && width==1280)Capture(Find(settings,"recordFormSurface"),"settings");
                }
            }
            // Supply only in-memory data so changing the original tabs can use the real selection handler.
            foreach(var gridName in new[]{"dgvMaterials","dgvPumps","dgvWorkers","dgvLinks"})
            {
                var grid=(DataGridView)Find(pumps,gridName);
                foreach(string n in new[]{"الرقم","اسم المادة","سعر المادة","حساب المخزون","ملاحظات","المستخدم","وقت الإدخال"})grid.Columns.Add(n,n);
            }
            shell.ClientSize=new Size(1280,720);
            Apply(pumps);tabs.addNewTab(shell,"تهيئة المواد والمضخات والعمال",pumps);
            var pumpTab=tabs.SelectedTab;
            var inner=(SuperTabControl)Find(pumps,"superTabControl1");
            inner.SelectedTabIndex=1;Application.DoEvents();
            Check(pumps.AcceptButton==Find(pumps,"btnAddPump") && !inner.CloseButtonOnTabsVisible,"original internal tab selection action");
            inner.SelectedTabIndex=0;Application.DoEvents();
            var materials=(DataGridView)Find(pumps,"dgvMaterials");
            materials.Rows.Add("1","بنزين","560","مخزون البترول","","مدير النظام","");
            materials.Rows.Add("2","سولار","650","مخزون الديزل","","مدير النظام","");
            Application.DoEvents();
            Check(!materials.EnableHeadersVisualStyles && materials.CellBorderStyle==DataGridViewCellBorderStyle.Single &&
                materials.AlternatingRowsDefaultCellStyle.BackColor==Color.FromArgb(237,242,253),"materials ledger");
            Capture(materials,"materials");
            Capture(tabs.TabStrip,"tabs");
            Capture(tabs,"station-setup");
            Check(tabs.TabStyle==inner.TabStyle && tabs.TabStyle==eSuperTabStyle.OfficeMobile2014,"different shell and station tab shapes");
            using(var bmp=new Bitmap(Path.Combine(output,"materials.png")))
            {
                var cell=materials.GetCellDisplayRectangle(1,-1,true);
                Check(bmp.GetPixel(cell.Left+4,cell.Top+4).ToArgb()==Color.FromArgb(212,229,255).ToArgb() &&
                    bmp.GetPixel(cell.Left+4,cell.Bottom-1).ToArgb()==Color.FromArgb(183,203,237).ToArgb(),"painted record header fill or outline");
                Check(materials.ColumnHeadersDefaultCellStyle.ForeColor.ToArgb()==Color.FromArgb(9,15,89).ToArgb(),"record header ink");
            }
            Check(tabs.TabFont.SizeInPoints==8 && tabs.TabFont.Name=="Tahoma" && tabs.CloseButtonOnTabsAlwaysDisplayed &&
                !permanent.CloseButtonVisible && pumpTab.CloseButtonVisible,"main tab type or close affordance");
            Check(tabs.SelectedTabFont.Name=="Tahoma" && tabs.SelectedTabFont.SizeInPoints==8 && tabs.SelectedTabFont.Bold &&
                pumpTab.Bounds.Width>=TextRenderer.MeasureText(pumpTab.Text,tabs.SelectedTabFont).Width+tabs.TabCloseButtonNormal.Width,
                "active tab clips its label or close icon");
            using(var original=new SuperTabControl {Dock=DockStyle.Top,Height=60,TabFont=tabs.TabFont,SelectedTabFont=tabs.SelectedTabFont,RightToLeft=RightToLeft.Yes})
            {
                shell.Controls.Add(original);
                var reference=original.CreateTab(pumpTab.Text);
                original.RecalcLayout();Application.DoEvents();
                int overlap=Rectangle.Intersect(pumpTab.Bounds,settingsTab.Bounds).Width;
                Check(pumpTab.Bounds.Width-overlap==reference.Bounds.Width && pumpTab.Bounds.Height==reference.Bounds.Height,
                    "curved tabs changed the previous footprint "+pumpTab.Bounds.Size+" overlap "+overlap+" vs "+reference.Bounds.Size);
            }
            using(var other=new Form())
            {
                tabs.addNewTab(shell,pumpTab.Text,other);
                var otherTab=tabs.SelectedTab;
                Check(tabs.SelectFormTab(pumpTab.Text,pumps.GetType()) && tabs.SelectedTab==pumpTab &&
                    tabs.SelectFormTab(pumpTab.Text,other.GetType()) && tabs.SelectedTab==otherTab,"identically named tabs select the wrong form");
                other.Close();
                tabs.SelectedTab=pumpTab;
                Application.DoEvents();
            }
            bool veto=true;int closeRequests=0;
            settings.FormClosing+=delegate(object s,FormClosingEventArgs e){closeRequests++;e.Cancel=veto;};
            ClickClose(tabs,settingsTab);
            Check(closeRequests==1 && tabs.Tabs.Contains(settingsTab) && !settings.IsDisposed,"close glyph missed its target or veto ignored");
            veto=false;ClickClose(tabs,settingsTab);
            Check(!tabs.Tabs.Contains(settingsTab) && settings.IsDisposed && tabs.Tabs.Contains(pumpTab),"wrong tab closed");
            tabs.CloseTab(permanent);
            Check(tabs.Tabs.Contains(permanent),"permanent tab closed");
            pumps.Close();Check(!tabs.Tabs.Contains(pumpTab),"form exit left a stale tab");
            Console.WriteLine("PASS two aligned settings columns, materials grid, internal tab events and main tab close/cancel");
        }
    }
    [STAThread] private static int Main(string[] args)
    {
        var bin=Path.GetFullPath(args[0]);output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve+=(s,e)=>{
            var path=Path.Combine(bin,new AssemblyName(e.Name).Name+".dll");return File.Exists(path)?Assembly.LoadFrom(path):null;
        };
        try
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Application.EnableVisualStyles();
            product=Assembly.LoadFrom(Path.Combine(bin,"PetroX.exe"));
            typeof(DisplayRegression).GetField("product",Members).SetValue(null,product);
            typeof(DisplayRegression).GetField("runtime",Members).SetValue(null,bin);
            using (GridCommandsRegression.IsolateSettings(product))
            {
            Defaults(9);
            if(args.Contains("--grid-commands")){GridCommandsRegression.Run(product);return 0;}
            if (args.Contains("--shell-menu")) { ShellMenu(); return 0; }
            if (args.Contains("--purchase")) { PurchaseFooter(); return 0; }
            SingleStatement();ShellMenu();MenuAndSettings();TrialBalanceHeaders();GridCommandsRegression.Run(product);EntryFieldPinRegression.Run(Apply);PurchaseEntry();
            PurchaseFooter();
            NoteCaption("frm_RecivingFound","txt_notes","comboBoxEx2");
            NoteCaption("frm_SpeandingFound","txt_notes","comboBoxEx2");
            NoteCaption("frmBuies","txtMoredNote","txtTrakNumber");
            NoteCaption("frmBuies","txtNote","txtPushType");
            Console.WriteLine("PASS receipt, payment and purchase notes match the preceding caption in their column");
            CheckPurchaseGridWidths();PurchaseAccountSelections();EditableComboInput();FeeDialog();CheckOtherGridDialogs();return 0;
            }
        }
        catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
