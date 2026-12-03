using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;

internal static class DisplayRegression
{
    static Assembly product;
    static string runtime, output;
    static readonly List<string> checks = new List<string>();
    static readonly BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    static Type Type(string name) { return product.GetType("Station_System." + name, true); }
    static object Read(object obj, string name)
    {
        System.Type t = obj as System.Type ?? obj.GetType();
        object instance = obj is System.Type ? null : obj;
        var p = t.GetProperty(name, all); if (p != null) return p.GetValue(instance, null);
        return t.GetField(name, all).GetValue(instance);
    }
    static void Write(object obj, string name, object value)
    {
        System.Type t = obj as System.Type ?? obj.GetType();
        object instance = obj is System.Type ? null : obj;
        var p = t.GetProperty(name, all); if (p != null) { p.SetValue(instance, value, null); return; }
        t.GetField(name, all).SetValue(instance, value);
    }
    static object Call(object obj, string name, params object[] args)
    {
        System.Type t = obj as System.Type ?? obj.GetType();
        object instance = obj is System.Type ? null : obj;
        var methods = t.GetMethods(all).Where(m => m.Name == name && m.GetParameters().Length == args.Length).ToArray();
        var method = methods.FirstOrDefault(m => m.GetParameters().Select((p, i) => args[i] == null || p.ParameterType.IsInstanceOfType(args[i])).All(v => v)) ?? methods.First();
        return method.Invoke(instance, args);
    }
    static void Check(bool passed, string name)
    {
        if (!passed) throw new InvalidOperationException(name);
        checks.Add(name);
    }
    static int ColorPixels(Bitmap bitmap, Color color, int inset)
    {
        int count=0;
        for(int y=inset;y<bitmap.Height-inset;y++)for(int x=inset;x<bitmap.Width-inset;x++)
            if(bitmap.GetPixel(x,y).ToArgb()==color.ToArgb())count++;
        return count;
    }
    static object Defaults() { return Call(Type("DisplayPreferences"), "CreateDefaults"); }
    static object Style(object prefs, string name) { return Read(prefs, name); }
    static float FontSize(object style) { return Convert.ToSingle(Read(style, "FontSize")); }
    static int Argb(object style, string field) { return (int)Read(style, field); }
    static void Current(object prefs)
    {
        var t = Type("PetroXDisplay");
        var revision=t.GetField("revision",all);
        if(revision!=null) revision.SetValue(null,(int)revision.GetValue(null)+1);
        var p = t.GetProperty("Current", all);
        if (p != null && p.GetSetMethod(true) != null) { p.SetValue(null, prefs, null); return; }
        var f = t.GetFields(all).FirstOrDefault(v => v.FieldType == Type("DisplayPreferences"));
        if (f == null) throw new MissingFieldException("No Current preference field");
        f.SetValue(null, prefs);
    }
    static Form DesignerForm(string name)
    { return DesignerType(Type("PL." + name)); }
    static Form DesignerType(System.Type type)
    {
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,System.Type.EmptyTypes,null);
        var initializeBase = new DynamicMethod("InitializeBaseWithoutDatabase", typeof(void), new[] { typeof(object) }, type, true);
        var il = initializeBase.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Castclass, type.BaseType); il.Emit(OpCodes.Call, constructor); il.Emit(OpCodes.Ret);
        ((Action<object>)initializeBase.CreateDelegate(typeof(Action<object>)))(form);
        Call(form, "InitializeComponent");
        return form;
    }
    static void SuppressDatabaseDisplayEvents(Form form)
    {
        var list=(EventHandlerList)typeof(Component).GetProperty("Events",all).GetValue(form,null);
        foreach(string name in new[]{"EVENT_LOAD","EVENT_SHOWN"})
        {
            var key=typeof(Form).GetField(name,all);
            if(key==null) throw new MissingFieldException("Expected WinForms event key: "+name);
            object value=key.GetValue(null);var handler=list[value];if(handler!=null) list.RemoveHandler(value,handler);
        }
    }
    static void InvisibleShow(Form form)
    {form.Opacity=0;form.ShowInTaskbar=false;form.Show();Application.DoEvents();}
    static Control Named(Form form, string name) { return (Control)Read(form, name); }
    static bool SameFont(Font font, object style)
    { return font.Name == (string)Read(style, "FontFamily") && Math.Abs(font.SizeInPoints - FontSize(style)) < .02f; }
    static void DefaultChecks()
    {
        object defaults = Defaults();
        using (Form quick = DesignerForm("frmDailySalse3"))
        {
            Check((int)Read(defaults, "ScreenBackArgb") == quick.BackColor.ToArgb(), "screen default copied from quick sale");
            foreach (var pair in new Dictionary<string,string>{{"Label","label20"},{"TextBox","txtNote"},{"ComboBox","cmbCurrencies"},{"DateTime","dtp"},{"Title","panelEx2"}})
            {
                object style=Style(defaults,pair.Key); Control control=Named(quick,pair.Value);
                Check(SameFont(control.Font,style), pair.Key+": default font matches quick-sale control");
                if(pair.Key!="Label")
                {
                    Check(control.ForeColor.ToArgb()==Argb(style,"ForeArgb"),pair.Key+": default foreground matches quick-sale control");
                    Check(control.BackColor.ToArgb()==Argb(style,"BackArgb"),pair.Key+": default background matches quick-sale control");
                }
            }
            var grid=(DataGridView)Named(quick,"dgvPumps");
            Check(SameFont(grid.ColumnHeadersDefaultCellStyle.Font,Style(defaults,"GridHeader")),"main grid header reference font copied");
            Check(SameFont(grid.DefaultCellStyle.Font,Style(defaults,"GridCell")),"main grid row reference font copied");
            Check(grid.ColumnHeadersDefaultCellStyle.Font.Style==(FontStyle)Read(Style(defaults,"GridHeader"),"FontStyle"),"main grid bold header preserved");
        }
        object clone=Call(defaults,"Clone");
        Check(Argb(Style(defaults,"Label"),"BackArgb")==Color.FromArgb(230,241,239).ToArgb(),"field labels default to the requested mint background");
        Check(!(bool)Read(defaults,"ButtonColorsConfigured"),"default settings preserve existing button colors");
        Write(Style(clone,"Label"),"FontSize",12f);
        Check(FontSize(Style(defaults,"Label"))==9f,"editing cloned settings leaves original defaults intact");
    }
    static void PersistenceChecks()
    {
        string file=Path.Combine(output,"isolated-settings.xml");
        object custom=Defaults(); Write(custom,"ScreenBackArgb",Color.AliceBlue.ToArgb());
        Write(custom,"GridBackArgb",Color.LightSteelBlue.ToArgb());Write(custom,"FieldBorderArgb",Color.Teal.ToArgb());Write(custom,"ButtonColorsConfigured",true);
        foreach(string name in new[]{"Title","Label","TextBox","ComboBox","GridHeader","GridCell","DateTime","Button"})
        { Write(Style(custom,name),"FontSize",12f);Write(Style(custom,name),"ForeArgb",Color.Navy.ToArgb());Write(Style(custom,name),"BackArgb",Color.LemonChiffon.ToArgb()); }
        Call(Type("PetroXDisplay"),"SaveToPath",custom,file);
        object loaded=Call(Type("PetroXDisplay"),"LoadFromPath",file);
        Check((int)Read(loaded,"ScreenBackArgb")==Color.AliceBlue.ToArgb(),"screen background survives persisted roundtrip");
        Check((int)Read(loaded,"GridBackArgb")==Color.LightSteelBlue.ToArgb()&&(int)Read(loaded,"FieldBorderArgb")==Color.Teal.ToArgb(),"independent grid background and field border persist");
        Check((bool)Read(loaded,"ButtonColorsConfigured"),"button color opt-in persists");
        foreach(string name in new[]{"Title","Label","TextBox","ComboBox","GridHeader","GridCell","DateTime","Button"})
        { Check(FontSize(Style(loaded,name))==12f && Argb(Style(loaded,name),"BackArgb")==Color.LemonChiffon.ToArgb(),name+": font size and colors survive persisted roundtrip"); }
        File.WriteAllText(file,"<malformed>");
        loaded=Call(Type("PetroXDisplay"),"LoadFromPath",file);
        Check(FontSize(Style(loaded,"Label"))==9f,"corrupt settings restore readable category defaults");
        object invalid=Defaults(); Write(Style(invalid,"Label"),"FontSize",1f);
        bool rejected=false;try {Call(Type("PetroXDisplay"),"SaveToPath",invalid,file);}catch(TargetInvocationException) {rejected=true;}
        Check(rejected,"unreadable font size rejected before persistence");
        object compact=Defaults();Write(Style(compact,"Button"),"FontSize",7f);
        Call(Type("PetroXDisplay"),"SaveToPath",compact,Path.Combine(output,"compact-seven-point.xml"));
        Check(FontSize(Style(Call(Type("PetroXDisplay"),"LoadFromPath",Path.Combine(output,"compact-seven-point.xml")),"Button"))==7f,"original seven-point button font survives save and load");
        Current(custom);
    }
    static void Apply(object prefs, Control root) {Current(prefs);Call(Type("PetroXDisplay"),"Apply",root);}
    static IEnumerable<Control> Descendants(Control root)
    { foreach(Control c in root.Controls) {yield return c;foreach(Control child in Descendants(c)) yield return child;} }
    static object Custom()
    {
        object prefs=Defaults();Write(prefs,"ScreenBackArgb",Color.AliceBlue.ToArgb());
        foreach(string name in new[]{"Title","Label","TextBox","ComboBox","GridHeader","GridCell","DateTime"})
        {Write(Style(prefs,name),"FontSize",12f);Write(Style(prefs,name),"ForeArgb",Color.Navy.ToArgb());Write(Style(prefs,name),"BackArgb",Color.LemonChiffon.ToArgb());}
        return prefs;
    }
    static Form SampleForm(out TextBox text,out ComboBox combo,out DataGridView grid)
    {
        var form=new Form {ClientSize=new Size(1100,680),ShowInTaskbar=false,Opacity=0,AutoScaleMode=AutoScaleMode.None};
        text=new TextBox {Name="txtInput",Text="قيمة",Bounds=new Rectangle(20,20,260,25)};
        combo=new ComboBox {Name="cmbInput",Bounds=new Rectangle(20,60,260,25)};combo.Items.Add("اختيار");
        var label=new Label {Name="lblInput",Text="اسم الحقل",Bounds=new Rectangle(330,20,220,30)};
        var date=new DateTimePicker {Name="dtpInput",Bounds=new Rectangle(20,100,260,25)};
        grid=new DataGridView {Name="dgvExample",Bounds=new Rectangle(20,155,800,230),AllowUserToAddRows=false,ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.EnableResizing};
        grid.Columns.Add("sample","العنوان");grid.Rows.Add("سجل عربي");
        grid.Columns.Add("semantic","تنبيه");grid.Columns[1].DefaultCellStyle.BackColor=Color.Lavender;
        grid.Rows[0].Cells[1].Value="لون ذو معنى";
        form.Controls.AddRange(new Control[]{text,combo,label,date,grid});
        return form;
    }
    static void ThemeChecks()
    {
        object prefs=Custom();TextBox text;ComboBox combo;DataGridView grid;
        using(Form form=SampleForm(out text,out combo,out grid))
        {
            Assembly data=Assembly.LoadFrom(Path.Combine(runtime,"dataAcess.dll"));
            var focus=data.GetType("dataAcess.events").GetMethod("addFocus",BindingFlags.Public|BindingFlags.Static);
            focus.Invoke(null,new object[]{text,false,true});focus.Invoke(null,new object[]{combo,false,true});
            Apply(prefs,form);
            Check(form.BackColor.ToArgb()==Color.AliceBlue.ToArgb(),"screen background applied");
            foreach(Control c in new Control[]{text,combo,form.Controls[2],form.Controls[3]})
            {Check(c.Font.SizeInPoints==12f,c.Name+": category font applied");Check(c.ForeColor.ToArgb()==Color.Navy.ToArgb(),c.Name+": category text color applied");Check(c is Label?(c.BackColor.A==0||c.BackColor.ToArgb()==form.BackColor.ToArgb()):c.BackColor.ToArgb()==Color.LemonChiffon.ToArgb(),c.Name+": field background applied while unpaired labels follow the screen surface");}
            Check(grid.DefaultCellStyle.Font.SizeInPoints==12 && grid.ColumnHeadersDefaultCellStyle.Font.SizeInPoints==12,"grid row/header category fonts applied");
            Check(grid.DefaultCellStyle.BackColor.ToArgb()==Color.LemonChiffon.ToArgb() && grid.ColumnHeadersDefaultCellStyle.BackColor.ToArgb()==Color.LemonChiffon.ToArgb(),"grid row/header category backgrounds applied");
            form.Show();Application.DoEvents();
            text.Focus();Application.DoEvents();Check(text.BackColor.ToArgb()==Color.LightSkyBlue.ToArgb(),"legacy text input preserves focus highlight");
            combo.Focus();Application.DoEvents();Check(text.BackColor.ToArgb()==Color.LemonChiffon.ToArgb(),"legacy text leave restores configured background");
            Check(combo.BackColor.ToArgb()==Color.LightSkyBlue.ToArgb(),"legacy combo input preserves focus highlight");
            text.Focus();Application.DoEvents();Check(combo.BackColor.ToArgb()==Color.LemonChiffon.ToArgb(),"legacy combo leave restores configured background");
            var dynamicText=new TextBox{Name="txtDynamic",Bounds=new Rectangle(320,60,220,25)};form.Controls.Add(dynamicText);Application.DoEvents();
            Check(dynamicText.Font.SizeInPoints==12 && dynamicText.BackColor.ToArgb()==Color.LemonChiffon.ToArgb(),"dynamically added controls receive current style");
            grid.CurrentCell=grid.Rows[0].Cells[0];grid.BeginEdit(false);Application.DoEvents();
            Check(grid.EditingControl!=null && grid.EditingControl.Font.SizeInPoints==12,"grid editor uses configured grid font");
            grid.EndEdit();form.Hide();
            object second=Custom();Write(Style(second,"GridCell"),"BackArgb",Color.Honeydew.ToArgb());Write(Style(second,"GridCell"),"ForeArgb",Color.Maroon.ToArgb());
            Apply(second,form);
            Check(grid.Columns[0].DefaultCellStyle.BackColor.ToArgb()==Color.Honeydew.ToArgb()&&grid.Columns[0].DefaultCellStyle.ForeColor.ToArgb()==Color.Maroon.ToArgb(),"changing saved grid colors again updates normal columns");
            Check(grid.Columns[1].DefaultCellStyle.BackColor.ToArgb()==Color.Lavender.ToArgb(),"semantic column background survives changing grid colors");
            Apply(Defaults(),form);
            Check(grid.Columns[0].DefaultCellStyle.BackColor.ToArgb()==SystemColors.Window.ToArgb()&&grid.Columns[0].DefaultCellStyle.ForeColor.ToArgb()==SystemColors.ControlText.ToArgb(),"restoring defaults clears prior configured column colors");
            var computed=new TextBox{Name="txtVariance",ReadOnly=true,Bounds=new Rectangle(650,30,220,25)};form.Controls.Add(computed);Apply(prefs,form);
            computed.BackColor=Color.Red;Apply(second,form);
            Check(computed.BackColor.ToArgb()==Color.Red.ToArgb(),"read-only computed warning retains semantic red across applying preferences");
            computed.BackColor=Color.White;
            Check(computed.BackColor.ToArgb()==Color.LemonChiffon.ToArgb(),"clearing computed warning returns configured background");
            var customFocus=new TextBox{Name="txtCustomFocus",Bounds=new Rectangle(650,75,220,25)};
            customFocus.GotFocus+=delegate{customFocus.BackColor=Color.Moccasin;};form.Controls.Add(customFocus);Apply(prefs,form);InvisibleShow(form);
            customFocus.Focus();Application.DoEvents();Check(customFocus.BackColor.ToArgb()==Color.Moccasin.ToArgb(),"existing custom focus cue remains intact");
            text.Focus();Application.DoEvents();Check(customFocus.BackColor.ToArgb()==Color.LemonChiffon.ToArgb(),"custom focus cue restores configured baseline on leave");form.Hide();
        }
        Assembly layout=Assembly.LoadFrom(Path.Combine(runtime,"special layout.dll"));
        using(var tabs=(Control)Activator.CreateInstance(layout.GetType("special_layout.CustomTabControl",true)))
        using(var host=new Form())
        {
            Font tabFont=(Font)Read(tabs,"TabFont"),selectedFont=(Font)Read(tabs,"SelectedTabFont");
            host.Controls.Add(tabs);Apply(Defaults(),host);
            Check(Equals(Read(tabs,"TabFont"),tabFont)&&Equals(Read(tabs,"SelectedTabFont"),selectedFont),"navigation tabs retain their original fonts after default title preferences");
            object titles=Defaults();Write(Style(titles,"Title"),"FontSize",18f);Write(Style(titles,"Title"),"ForeArgb",Color.Maroon.ToArgb());Apply(titles,host);
            Check(Equals(Read(tabs,"TabFont"),tabFont)&&Equals(Read(tabs,"SelectedTabFont"),selectedFont),"title font and color preferences leave navigation tab fonts unchanged");
        }
        using(Form titleForm=DesignerForm("frmDailySalse3"))
        {
            object panel=Named(titleForm,"panelEx2");object skin=Read(panel,"Style");object back=Read(skin,"BackColor1");
            object originalColor=Read(back,"Color"),originalScheme=Read(back,"ColorSchemePart");
            object colored=Defaults();Write(Style(colored,"Title"),"BackArgb",Color.Red.ToArgb());Apply(colored,titleForm);
            Check(((Color)Read(back,"Color")).ToArgb()==Color.Red.ToArgb(),"title solid background reaches PanelEx skin");
            Apply(Defaults(),titleForm);
            Check(Read(back,"Color").Equals(originalColor)&&Read(back,"ColorSchemePart").Equals(originalScheme),"restoring transparent title restores original PanelEx skin");
        }
        using(Form dashboard=(Form)Activator.CreateInstance(Type("PL.frm_dashboard")))
        {
            Color back=dashboard.BackColor;var snapshots=Descendants(dashboard).Select(c=>new{Control=c,Font=c.Font,Back=c.BackColor,Fore=c.ForeColor}).ToArray();
            Apply(prefs,dashboard);
            Check(dashboard.BackColor==back && snapshots.All(s=>s.Control.Font.Equals(s.Font)&&s.Control.BackColor==s.Back&&s.Control.ForeColor==s.Fore),"dashboard control tree excluded from display settings");
        }
        Current(Defaults());
    }
    static void UiScreenshots()
    {
        Current(Defaults());
        using(Form settings=(Form)Activator.CreateInstance(Type("PL.frm_DisplaySettings")))
        {
            Call(Type("PetroXDisplay"),"Apply",settings);
            InvisibleShow(settings);
            using(var bitmap=new Bitmap(settings.Width,settings.Height)) {settings.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(output,"display-settings.png"));}
            Check(settings.Controls.Count>0,"settings screen constructs without database dependency");
            var previewGrid=(DataGridView)Read(settings,"previewGrid");
            Check(Math.Abs(previewGrid.DefaultCellStyle.Font.SizeInPoints-9.75f)<.02f&&Math.Abs(previewGrid.ColumnHeadersDefaultCellStyle.Font.SizeInPoints-9.75f)<.02f,"preview grid retains exact default 9.75-point fonts");
            Check(settings.RightToLeft==RightToLeft.Yes && settings.RightToLeftLayout,"settings uses Arabic right-to-left layout");
            var editors=(IList)Read(settings,"editors");
            Check(editors.Count==9,"field, main-menu and button categories are editable");
            foreach(object editor in editors)
            {
                var size=(NumericUpDown)Read(editor,"Size");
                Check(size.Minimum==7 && size.Maximum==18,"font editor allows original small sizes "+Read(editor,"Element"));
                var rectangle=size.RectangleToScreen(size.ClientRectangle);
                var tabs=Descendants(settings).OfType<TabControl>().First();
                Check(tabs.RectangleToScreen(tabs.ClientRectangle).Contains(rectangle),"category font editor visible within tab "+Read(editor,"Element"));
            }
            object current=Read(Type("PetroXDisplay"),"Current");
            Call(settings,"LoadDraft",Custom());
            Check(!(bool)Read(settings,"dirty"),"loading a settings draft starts clean");
            var labelEditor=editors.Cast<object>().First(e=>Read(e,"Element").ToString()=="Label");
            ((NumericUpDown)Read(labelEditor,"Size")).Value=13;
            Check((bool)Read(settings,"dirty"),"editing category marks pending changes");
            Check(((Control)Read(settings,"previewLabel")).Font.SizeInPoints==13,"changing font updates preview immediately");
            var foreButton=(Button)Read(labelEditor,"Foreground");
            var backButton=(Button)Read(labelEditor,"Background");
            Check(foreButton.Font.SizeInPoints==13&&backButton.Font.SizeInPoints==13,"row color buttons immediately preview the selected font size");
            Check(backButton.BackColor.ToArgb()==Color.LemonChiffon.ToArgb()&&backButton.ForeColor.ToArgb()==Color.Navy.ToArgb(),"row color buttons preview the selected foreground and background together");
            var buttonEditor=editors.Cast<object>().First(e=>Read(e,"Element").ToString()=="Button");
            ((NumericUpDown)Read(buttonEditor,"Size")).Value=8;
            Check(!(bool)Read(Read(settings,"draft"),"ButtonColorsConfigured"),"editing button font leaves original action colors preserved");
            Call(Type("PL.frm_DisplaySettings"),"SetColor",(Button)Read(buttonEditor,"Background"),Color.MediumSeaGreen.ToArgb());Call(settings,"Edited");
            Check((bool)Read(Read(settings,"draft"),"ButtonColorsConfigured"),"choosing a button color opts in to custom action colors");
            var buttonPreview=(Button)Read(settings,"previewButton");
            Check(buttonPreview.Font.SizeInPoints==8&&buttonPreview.BackColor.ToArgb()==Color.MediumSeaGreen.ToArgb(),"button preview shows chosen compact font and color");
            Call(Type("PL.frm_DisplaySettings"),"SetColor",(Button)Read(settings,"gridColor"),Color.LightSteelBlue.ToArgb());Call(settings,"Edited");
            Check(previewGrid.BackgroundColor.ToArgb()==Color.LightSteelBlue.ToArgb()&&previewGrid.DefaultCellStyle.BackColor.ToArgb()==Color.LemonChiffon.ToArgb(),"grid empty background changes independently from cell background");
            Check(FontSize(Style(current,"Label"))==9,"preview edits leave active settings untouched");
            Call(settings,"LoadDraft",Defaults());
            Check(!(bool)Read(settings,"dirty")&&((Control)Read(settings,"previewLabel")).Font.SizeInPoints==9,"resetting draft restores exact default preview");
            Check(!(bool)Read(Read(settings,"draft"),"ButtonColorsConfigured"),"resetting draft restores original button color behavior");
            var displayTabs=Descendants(settings).OfType<TabControl>().First();displayTabs.SelectedIndex=1;
            Application.DoEvents();
            using(var bitmap=new Bitmap(settings.Width,settings.Height)) {settings.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(output,"display-preview.png"));}
            var headerStyle=Style(Custom(),"MainMenu");Write(headerStyle,"FontSize",14f);Write(headerStyle,"FontFamily","Segoe UI");Write(headerStyle,"ForeArgb",Color.Khaki.ToArgb());Write(headerStyle,"BackArgb",Color.DarkSlateBlue.ToArgb());
            object headerDraft=Defaults();Write(headerDraft,"MainMenu",headerStyle);Call(settings,"LoadDraft",headerDraft);
            displayTabs.SelectedIndex=2;Application.DoEvents();
            using(var bitmap=new Bitmap(settings.Width,settings.Height)) {settings.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(output,"display-header-preview.png"));}
        }
        using(var host=new Form {ClientSize=new Size(800,340),Opacity=0,ShowInTaskbar=false})
        using(Form settings=(Form)Activator.CreateInstance(Type("PL.frm_DisplaySettings")))
        {
            settings.TopLevel=false;settings.FormBorderStyle=FormBorderStyle.None;settings.Dock=DockStyle.Fill;
            host.Controls.Add(settings);settings.Show();InvisibleShow(host);
            foreach(string name in new[]{"saveDisplay","resetDisplay","closeDisplay"})
            {
                Control action=Descendants(settings).Single(c=>c.Name==name);
                Check(settings.RectangleToScreen(settings.ClientRectangle).Contains(action.RectangleToScreen(action.ClientRectangle)),"embedded settings retains visible footer: "+name);
                Check(action.Margin==Padding.Empty&&action.Padding==Padding.Empty,"footer action has no margins or padding: "+name);
                Size fullText=TextRenderer.MeasureText(action.Text,action.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPadding);
                using(var expected=new Bitmap(fullText.Width+2,action.Font.Height+4))
                using(var actual=new Bitmap(action.Width,action.Height))
                {
                    using(var graphics=Graphics.FromImage(expected)){graphics.Clear(action.BackColor);TextRenderer.DrawText(graphics,action.Text,action.Font,new Rectangle(1,1,fullText.Width,action.Font.Height+2),action.ForeColor,TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter);}
                    action.DrawToBitmap(actual,new Rectangle(Point.Empty,actual.Size));
                    Check(ColorPixels(actual,action.ForeColor,1)>=ColorPixels(expected,action.ForeColor,0)*.9,"compact footer retains complete text glyphs: "+name);
                }
            }
            using(var bitmap=new Bitmap(host.Width,host.Height)){host.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(output,"embedded-display-settings.png"));}
        }
        using(Form quick=DesignerForm("frmDailySalse3"))
        {
            Call(Type("PetroXDisplay"),"Apply",quick);
            SuppressDatabaseDisplayEvents(quick);InvisibleShow(quick);
            using(var bitmap=new Bitmap(quick.Width,quick.Height)) {quick.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(output,"quick-sale-defaults.png"));}
            Check(Named(quick,"txtNote").Font.SizeInPoints==9,"quick-sale default input remains 9 points");
        }
    }
    static void HeaderChecks()
    {
        object prefs=Defaults();object main=Style(prefs,"MainMenu");
        Write(main,"FontSize",16f);Write(main,"FontFamily","Segoe UI");Write(main,"ForeArgb",Color.Khaki.ToArgb());Write(main,"BackArgb",Color.DarkSlateBlue.ToArgb());
        object clone=Call(prefs,"Clone");Write(Style(clone,"MainMenu"),"FontSize",12f);
        Check(FontSize(main)==16f,"main-menu draft cloning does not mutate active preferences");
        string file=Path.Combine(output,"header-roundtrip.xml");Call(Type("PetroXDisplay"),"SaveToPath",prefs,file);
        object loaded=Call(Type("PetroXDisplay"),"LoadFromPath",file);
        Check(FontSize(Style(loaded,"MainMenu"))==16f&&Argb(Style(loaded,"MainMenu"),"BackArgb")==Color.DarkSlateBlue.ToArgb(),"main-menu font and colors persist independently of field categories");
        string xml=File.ReadAllText(file);int start=xml.IndexOf("<MainMenu");int end=xml.IndexOf("/>",start)+2;
        File.WriteAllText(file,xml.Remove(start,end-start));loaded=Call(Type("PetroXDisplay"),"LoadFromPath",file);
        Check(FontSize(Style(loaded,"MainMenu"))==FontSize(Style(Defaults(),"MainMenu"))&&FontSize(Style(loaded,"Label"))==FontSize(Style(prefs,"Label")),"older seven-category settings retain saved values and receive header defaults");
        string legacy=File.ReadAllText(file);int buttonStart=legacy.IndexOf("<Button");int buttonEnd=legacy.IndexOf("/>",buttonStart)+2;
        legacy=legacy.Remove(buttonStart,buttonEnd-buttonStart);
        legacy=System.Text.RegularExpressions.Regex.Replace(legacy," (gridBack|fieldBorder|buttonColors)=\"[^\"]*\"","");
        File.WriteAllText(file,legacy);loaded=Call(Type("PetroXDisplay"),"LoadFromPath",file);
        Check(FontSize(Style(loaded,"Button"))==FontSize(Style(Defaults(),"Button"))&&!(bool)Read(loaded,"ButtonColorsConfigured")&&(int)Read(loaded,"GridBackArgb")==SystemColors.Window.ToArgb(),"legacy files receive button and grid defaults while preserving original action colors");
        using(Form form=new Form {ClientSize=new Size(1280,400),Opacity=0,ShowInTaskbar=false})
        {
            Control header=(Control)Activator.CreateInstance(Type("PL.PetroXHeader"));header.Dock=DockStyle.Top;
            var menu=new MenuStrip();var item=new ToolStripMenuItem("تهيئة");item.DropDownItems.Add("الإشعارات");menu.Items.Add(item);Write(header,"Menu",menu);form.Controls.Add(header);
            Apply(prefs,form);InvisibleShow(form);
            var searchPanel=(Control)Read(header,"searchPanel");
            foreach(Control c in Descendants(header).Where(c=>!searchPanel.Contains(c)))
                Check(c.BackColor.ToArgb()==Color.DarkSlateBlue.ToArgb()&&c.ForeColor.ToArgb()==Color.Khaki.ToArgb(),"configured header surface: "+c.GetType().Name+"/"+c.Name);
            Check(searchPanel.Controls.Cast<Control>().All(c=>c.BackColor.ToArgb()==Color.White.ToArgb()),"white search interior");
            Check(header.BackColor.ToArgb()==Color.DarkSlateBlue.ToArgb(),"header background applied independently from screen background");
            Check(menu.Font.SizeInPoints==16f&&item.Font.SizeInPoints==16f&&item.DropDownItems[0].Font.SizeInPoints==16f,"menu and nested menu text use configured font");
            var date=(Label)Read(header,"dateLabel");Check(date.Width>=TextRenderer.MeasureText(date.Text,date.Font).Width,"enlarged date font retains the complete date text");
            var logoImage=(Bitmap)Read(header,"headerLogo");Check(logoImage.GetPixel(0,0).A==0,"logo background haze is transparent over the configured header color");
            object renderer=menu.Renderer;Check(((Color)Read(renderer,"BackgroundColor")).ToArgb()==Color.DarkSlateBlue.ToArgb()&&((Color)Read(renderer,"TextColor")).ToArgb()==Color.Khaki.ToArgb(),"menu renderer uses saved foreground and background");
            var search=(TextBox)Descendants(header).First(c=>c is TextBox);search.Focus();Application.DoEvents();
            Check(search.BackColor.ToArgb()==Color.White.ToArgb() && search.ForeColor.GetBrightness()<.5f,"focused search remains readable on white");
            using(var bitmap=new Bitmap(searchPanel.Width,searchPanel.Height))
            {
                searchPanel.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));
                Check(bitmap.GetPixel(0,0).ToArgb()==Color.DarkSlateBlue.ToArgb() && bitmap.GetPixel(6,bitmap.Height/2).ToArgb()==Color.White.ToArgb(),"only the rounded interior is white");
            }
            using(var bitmap=new Bitmap(header.Width,header.Height))
            {header.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(output,"configured-header.png"));Check(bitmap.GetPixel(1,1).ToArgb()==Color.DarkSlateBlue.ToArgb(),"painted header uses configured background");}
            Apply(Defaults(),form);Check(header.BackColor.ToArgb()==Argb(Style(Defaults(),"MainMenu"),"BackArgb"),"header colors restore to defaults");
        }
        Current(Defaults());
    }
    static void RegisteredDesignerSmoke()
    {
        var registry=(IDictionary)Read(Type("PetroXDpiDesignSizes"),"Sizes");
        Assembly data=Assembly.LoadFrom(Path.Combine(runtime,"dataAcess.dll"));
        var records=new List<Dictionary<string,object>>();int built=0,skipped=0,failed=0;
        Current(Defaults());
        foreach(DictionaryEntry entry in registry)
        {
            string fullName=(string)entry.Key;
            Console.WriteLine("Smoke "+fullName);
            var record=new Dictionary<string,object>{{"form",fullName}};
            System.Type type=product.GetType(fullName,false)??data.GetType(fullName,false);
            if(type==null) {record["status"]="not_found";skipped++;records.Add(record);continue;}
            Form form=null;
            try {form=RegisteredForm(type);}
            catch(Exception error) {record["status"]="constructor_bypass_unsupported";record["reason"]=error.ToString();skipped++;records.Add(record);continue;}
            try
            {
                var original=Descendants(form).ToArray();
                Call(Type("PetroXDisplay"),"Apply",form);
                var final=Descendants(form).ToArray();
                if(!original.All(c=>final.Contains(c)&&!c.IsDisposed)) throw new InvalidOperationException("Original controls lost in viewport installation");
                foreach(Control c in final)
                {
                    if((bool)Call(Type("PetroXDisplay"),"Excluded",c)) continue;
                    if(c is TextBoxBase || c is ComboBox || c is DateTimePicker)
                        if(Math.Abs(c.Font.SizeInPoints-9f)>.02f) throw new InvalidOperationException(c.Name+" input font did not normalize to9: "+c.Font);
                    var grid=c as DataGridView;
                    if(grid!=null && Math.Abs(grid.DefaultCellStyle.Font.SizeInPoints-9.75f)>.02f) throw new InvalidOperationException(c.Name+" grid font did not normalize: "+grid.DefaultCellStyle.Font);
                }
                record["status"]="passed";record["originalControls"]=original.Length;record["finalControls"]=final.Length;built++;
            }
            catch(Exception error){record["status"]="failed";record["reason"]=error.ToString();failed++;}
            finally {try{form.Dispose();}catch(Exception error){record["disposeNote"]=error.Message;}}
            records.Add(record);
        }
        File.WriteAllText(Path.Combine(output,"registered-forms.json"),new JavaScriptSerializer().Serialize(new Dictionary<string,object>{{"registryCount",registry.Count},{"passed",built},{"unsupportedConstructorBypass",skipped},{"failed",failed},{"forms",records},{"databaseAccess",false}}));
        Console.WriteLine("Registered form smoke: "+built+" passed, "+skipped+" constructor-only unsupported, "+failed+" failed.");
        Check(failed==0,"registered designer forms apply without exceptions or lost controls");
    }
    static Form RegisteredForm(System.Type type)
    {
        string name=type.Name;
        if(new[]{"frm_BasicSystemSettings","frm_AccountNotifications","frm_DisplaySettings","frm_TankConsumptionHistory","frm_TankConsumptionStart","frm_TankQuantityReport","frm_TanksSetup","frm_TankTransfer","frmDailySalesPayment"}.Contains(name))
            return (Form)Activator.CreateInstance(type);
        if(name=="AccountSearchDialog")
        {
            object accounts=Activator.CreateInstance(typeof(List<>).MakeGenericType(Type("PL.DailySalesPaymentAccount")));
            return (Form)Activator.CreateInstance(type,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new[]{accounts},null);
        }
        if(name=="frmSalesReturnTankDistribution")
        {
            var materialType=Type("PL.SalesReturnMaterialQuantity");var tankType=Type("PL.SalesReturnTankOption");
            object material=Activator.CreateInstance(materialType);Write(material,"MaterialId",1L);Write(material,"MaterialName","بنزين");Write(material,"Quantity",10m);
            object tank=Activator.CreateInstance(tankType);Write(tank,"TankId",1L);Write(tank,"MaterialId",1L);Write(tank,"TankName","خزان");Write(tank,"CapacityLiters",1000m);Write(tank,"AvailableLiters",100m);
            Array materials=Array.CreateInstance(materialType,1);materials.SetValue(material,0);Array tanks=Array.CreateInstance(tankType,1);tanks.SetValue(tank,0);
            return (Form)Activator.CreateInstance(type,new object[]{materials,tanks,null,null,false});
        }
        return DesignerType(type);
    }
    static void MaximumFontSamples()
    {
        foreach(string name in new[]{"frmDailySalse3","frm_accounts","frm_AccountingReport","frmBuies","frmReturnsMaterials"})
        using(Form form=DesignerForm(name))
        {
            object defaults=Defaults();Apply(defaults,form);
            Control[] original=Descendants(form).ToArray();
            object maximum=Defaults();foreach(string category in new[]{"Title","Label","TextBox","ComboBox","GridHeader","GridCell","DateTime"}) Write(Style(maximum,category),"FontSize",18f);
            Apply(maximum,form);
            var final=Descendants(form).ToArray();
            Check(original.All(c=>final.Contains(c)&&!c.IsDisposed),name+": font changes retain all original fields and controls");
            foreach(Control field in Descendants(form).Where(c=>c is TextBoxBase||c is ComboBox||c is DateTimePicker))
                if(Math.Abs(field.Font.SizeInPoints-18f)>.02f) throw new InvalidOperationException(name+"/"+field.Name+" maximum field font was reduced");
            Check(true,name+": maximum category point size retained");
            Apply(defaults,form);Check(original.All(c=>!c.IsDisposed),name+": restoring defaults retains all original controls");
        }
        Current(Defaults());
    }
    [STAThread] static int Main(string[] args)
    {
        runtime=Path.GetFullPath(args[0]);output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve+=(s,e)=>{string p=Path.Combine(runtime,new AssemblyName(e.Name).Name+".dll");return File.Exists(p)?Assembly.LoadFrom(p):null;};
        try
        {
            product=Assembly.LoadFrom(Path.Combine(runtime,"PetroX.exe"));
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            if(args.Length>2&&args[2]=="report")
            {
                var data=Assembly.LoadFrom(Path.Combine(runtime,"dataAcess.dll"));Current(Defaults());Console.WriteLine("Construct report");var form=DesignerType(data.GetType("dataAcess.Reports.frmShowReport"));Console.WriteLine("Apply report");Call(Type("PetroXDisplay"),"Apply",form);Console.WriteLine("Dispose report");form.Dispose();Console.WriteLine("Complete report");return 0;
            }
            if(args.Length>2&&args[2]=="payment")
            {
                Current(Defaults());using(Form form=(Form)Activator.CreateInstance(Type("PL.frmDailySalesPayment")))
                {
                    Call(Type("PetroXDisplay"),"Apply",form);foreach(var grid in Descendants(form).OfType<DataGridView>())
                    {
                        Console.WriteLine(grid.Name+" default "+grid.DefaultCellStyle.Font+" cols "+grid.Columns[0].DefaultCellStyle.Font);
                        var style=grid.DefaultCellStyle.Clone();style.Font=new Font("Segoe UI",21f);Console.WriteLine("clone21 "+style.Font);style.Font=new Font("Segoe UI",9.75f);Console.WriteLine("clone9.75 "+style.Font);grid.DefaultCellStyle=style;Console.WriteLine("assigned clone "+grid.DefaultCellStyle.Font);
                    }
                }return 0;
            }
            Console.WriteLine("DefaultChecks");DefaultChecks();Console.WriteLine("PersistenceChecks");PersistenceChecks();Console.WriteLine("ThemeChecks");ThemeChecks();Console.WriteLine("UiScreenshots");UiScreenshots();Console.WriteLine("HeaderChecks");HeaderChecks();Console.WriteLine("RegisteredDesignerSmoke");RegisteredDesignerSmoke();Console.WriteLine("MaximumFontSamples");MaximumFontSamples();
            File.WriteAllText(Path.Combine(output,"verification.json"),new JavaScriptSerializer().Serialize(new Dictionary<string,object>{{"passed",true},{"assertions",checks.Count},{"checks",checks},{"databaseAccess",false},{"userSettingsModified",false},{"screenshots",new[]{"display-settings.png","display-preview.png","quick-sale-defaults.png","display-header-preview.png","configured-header.png"}}}));
            Console.WriteLine("Passed "+checks.Count+" display assertions. No database or user-settings writes.");return 0;
        }
        catch(Exception e) {File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());Console.WriteLine(e);return 1;}
    }
}
