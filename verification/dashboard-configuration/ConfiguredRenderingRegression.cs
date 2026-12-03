using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Web.Script.Serialization;

internal static class ConfiguredRenderingRegression
{
    private static Assembly assembly;
    private static int passed;
    private static readonly List<string> checks = new List<string>();
    private static readonly List<string> images = new List<string>();
    private static object New(string name) { return Activator.CreateInstance(assembly.GetType("Station_System.PL." + name, true)); }
    private static void Set(object target, string property, object value) { target.GetType().GetProperty(property).SetValue(target, value, null); }
    private static object Get(object target, string property) { return target.GetType().GetProperty(property).GetValue(target, null); }
    private static IList List(string name) { return (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(assembly.GetType("Station_System.PL." + name, true))); }
    private static void Assert(bool condition, string text)
    { if (!condition) throw new InvalidOperationException(text); passed++; checks.Add(text); }
    private static object Snapshot()
    {
        var type = assembly.GetType("Station_System.PL.DashboardSnapshot", true);
        var snapshot = type.GetMethod("Empty").Invoke(null, new object[] { new DateTime(2026,11,21), "معاينة اختبار مستقلة" });
        Set(snapshot, "Loaded", true); Set(snapshot, "Currency", "ر.ي"); Set(snapshot,"UpdatedAt",DateTime.Now);
        Set(snapshot,"ConfiguredItems",List("DashboardConfiguredValue")); return snapshot;
    }
    private static object Item(int id, string kind, int points)
    {
        var definition = New("DashboardItemDefinition");
        Set(definition,"Id",id); Set(definition,"Title",kind == "Card" ? "رصيد المبيعات" : kind == "Tanks" ? "خزانات الوقود" : kind == "Donut" ? "نسب أرصدة الحسابات" : kind == "Bars" ? "مقارنة المخزون" : kind == "Line" ? "منحنى الحسابات" : "تفاصيل الموردين");
        Set(definition,"DisplayKind",kind); Set(definition,"SourceKind",kind == "Tanks" ? "Tanks" : "Accounts");
        Set(definition,"IconKey",kind == "Card" ? "sales" : kind == "Tanks" ? "fuel" : "customers");
        Set(definition,"Description","وصف العنصر يظهر بخط صغير");
        var item = New("DashboardConfiguredValue"); Set(item,"Definition",definition); Set(item,"Unit",kind == "Tanks" ? "لتر" : "ر.ي"); Set(item,"Note","وصف العنصر يظهر بخط صغير");
        var list = List("DashboardValuePoint"); decimal sum = 0;
        for(int i=0;i<points;i++)
        {
            var point=New("DashboardValuePoint"); decimal amount = kind == "Tanks" ? 130 + i * 7 : (i + 1) * 1173.25m;
            if (kind == "Donut" && i == 1) amount = -amount;
            Set(point,"Label",kind == "Tanks" ? "خزان " + (i+1) : "الحساب " + (i+1)); Set(point,"Value",(decimal?)amount);
            Set(point,"Capacity",(decimal?)400m); Set(point,"Detail","123100" + i); Set(point,"Date",(DateTime?)new DateTime(2026,11,1).AddDays(i));
            list.Add(point); sum += amount;
        }
        Set(item,"Points",list); Set(item,"Value",(decimal?)sum); return item;
    }
    private static void Apply(Control view, object snapshot)
    { view.GetType().GetMethod("SetSnapshot").Invoke(view,new object[]{snapshot}); Application.DoEvents(); }
    private static void Image(Control view,string path)
    { using(var bitmap=new Bitmap(view.Width,view.Height)) { view.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size)); bitmap.Save(path); } images.Add(Path.GetFileName(path)); }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime=Path.GetFullPath(args[0]), output=Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender,ResolveEventArgs e)
        { string path=Path.Combine(runtime,new AssemblyName(e.Name).Name+".dll"); return File.Exists(path)?Assembly.LoadFrom(path):null; };
        try
        {
            assembly=Assembly.LoadFrom(Path.Combine(runtime,"PetroX.exe")); Application.EnableVisualStyles();
            using(var form=new Form{StartPosition=FormStartPosition.Manual,Location=new Point(-30000,-30000),ClientSize=new Size(1320,870),ShowInTaskbar=false})
            using(var view=(Control)New("DashboardView"))
            {
                view.Dock=DockStyle.Fill; form.Controls.Add(view); form.Show(); Application.DoEvents();
                var snapshot=Snapshot(); var items=(IList)Get(snapshot,"ConfiguredItems");
                string[] kinds={"Card","Donut","Tanks","Bars","Line","Table"};
                for(int i=0;i<kinds.Length;i++) items.Add(Item(100+i,kinds[i],20));
                Apply(view,snapshot);
                Assert((int)Get(view,"VisibleConfiguredItemCount")==6,"all six configured display kinds are rendered");
                Assert(view.AccessibleDescription.Contains("رصيد المبيعات"),"configured titles and values are accessible");
                var panels=view.Controls.Cast<Control>().Where(c=>c.GetType().Name=="DashboardItemViewport").ToList();
                Assert(panels.Count==5,"custom panels created only for non-card elements");
                foreach(var panel in panels)
                {
                    Assert((int)Get(panel,"PointCount")==20,"all source records retained "+panel.Name);
                    panel.GetType().GetMethod("ScrollTo").Invoke(panel,new object[]{20}); Application.DoEvents();
                    Assert((int)Get(panel,"ScrollOffset")==Math.Max(0,20-(int)Get(panel,"PageSize")),"last source record reachable "+panel.Name);
                    panel.GetType().GetMethod("ScrollTo").Invoke(panel,new object[]{0});
                }
                Image(view,Path.Combine(output,"configured-items-dark.png"));
                Set(view,"DarkMode",false); Application.DoEvents(); Image(view,Path.Combine(output,"configured-items-light.png"));
                Assert(panels.All(c=>(bool)Get(c,"DarkMode")==false),"all configured panels follow theme change");
                var dpiPanel=panels.Single(c=>c.Name=="configuredItem105");
                int normalPage=(int)Get(dpiPanel,"PageSize");
                using(var bitmap=new Bitmap(dpiPanel.Width,dpiPanel.Height))
                {
                    bitmap.SetResolution(144,144);
                    using(var graphics=Graphics.FromImage(bitmap))
                        dpiPanel.GetType().GetMethod("OnPaint",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(dpiPanel,new object[]{new PaintEventArgs(graphics,dpiPanel.ClientRectangle)});
                    Assert((int)Get(dpiPanel,"PageSize")<normalPage,"custom panels recompute visible rows when monitor DPI increases");
                }
                var only=Snapshot(); ((IList)Get(only,"ConfiguredItems")).Add(Item(900,"Card",1)); Apply(view,only);
                Assert(view.Controls.Cast<Control>().Count(c=>c.GetType().Name=="DashboardItemViewport")==0,"removed elements dispose their viewports");
                Assert(!view.AccessibleDescription.Contains("نسب أرصدة الحسابات"),"hidden item data removed from accessibility text");
                Assert(view.Controls.Cast<Control>().Where(c=>c.Name=="weeklyChart"||c.Name=="paymentChart"||c.Name=="pumpRecords").All(c=>!c.Visible),"hidden native sections have no visible controls");
                var denied=Snapshot(); Set(denied,"Status","لم يُسمح بعرض الإحصائية لهذا المستخدم"); Apply(view,denied);
                Assert((int)Get(view,"VisibleConfiguredItemCount")==0,"denied snapshot removes all elements");
                Assert(!view.AccessibleDescription.Contains("رصيد المبيعات"),"revocation clears prior card values");
                Assert(view.Controls.Cast<Control>().Where(c=>c.Name!="dashboardHorizontalScroll"&&c.Name!="dashboardVerticalScroll").All(c=>!c.Visible),"revocation hides all chart controls");
                var defaults=Snapshot();
                var definitions=(IList)assembly.GetType("Station_System.PL.DashboardConfigurationRepository",true).GetMethod("CreateDefaults").Invoke(null,null);
                object tankItem=null;
                foreach(var definition in definitions)
                {
                    var item=Item((int)Get(definition,"Id"),(string)Get(definition,"DisplayKind"),1);
                    Set(item,"Definition",definition); Set(item,"Note","");
                    ((IList)Get(defaults,"ConfiguredItems")).Add(item);
                    if((string)Get(definition,"BuiltinKey")=="section:tanks") tankItem=item;
                }
                var tank=New("DashboardFuelStock"); Set(tank,"Name","خزان اختبار"); Set(tank,"Liters",(decimal?)130m); Set(tank,"Capacity",(decimal?)400m);
                ((IList)Get(defaults,"FuelStocks")).Add(tank);
                Apply(view,defaults);
                Assert((float)view.GetType().GetProperty("ConfiguredMinimumHeight",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(view,null)==750f,"default configured dashboard preserves original 750-pixel baseline");
                Assert(view.Controls.Cast<Control>().Count(c=>c.GetType().Name=="DashboardItemViewport")==0,"default sections retain existing native chart controls");
                Assert(view.Controls.Cast<Control>().Single(c=>c.Name=="fuelChart").Visible,"native tank chart becomes visible after access restoration");
                Set(Get(tankItem,"Definition"),"Description","وصف جديد للخزانات"); Set(tankItem,"Note","وصف جديد للخزانات");
                Apply(view,defaults);
                Assert(view.Controls.Cast<Control>().Count(c=>c.GetType().Name=="DashboardItemViewport")==1,"edited native section uses configurable viewport to show its description");
                Assert(!view.Controls.Cast<Control>().Single(c=>c.Name=="fuelChart").Visible,"replaced native chart remains hidden");
                Image(view,Path.Combine(output,"configured-defaults-light.png"));
                var large=Snapshot(); for(int i=0;i<35;i++)((IList)Get(large,"ConfiguredItems")).Add(Item(1000+i,"Table",100)); Apply(view,large);
                Assert((int)Get(view,"VisibleConfiguredItemCount")==35,"large definition list retains all elements");
                Assert(((Size)Get(view,"ScrollContentSize")).Height>form.ClientSize.Height,"large dashboard scrolls to all configured elements");
                form.ClientSize=new Size(800,520); Application.DoEvents();
                using(var bitmap=new Bitmap(view.Width,view.Height)) view.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));
                Assert(((Size)Get(view,"ScrollContentSize")).Width>=1280,"small viewport keeps readable baseline and horizontal scrolling");
            }
            File.WriteAllText(Path.Combine(output,"configured-render-results.json"),new JavaScriptSerializer().Serialize(new{Passed=passed,Failed=0,Checks=checks,Screenshots=images,ProductionDatabaseWrites=false}));
            Console.WriteLine("Passed="+passed+" Failed=0"); return 0;
        }
        catch(Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
