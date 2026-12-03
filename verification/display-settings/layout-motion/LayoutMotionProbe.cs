using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;
class LayoutMotionProbe
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    static Assembly product;
    static int layouts,invalidations,sizes;
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h,int command);
    static IEnumerable<Control> All(Control root){yield return root;foreach(Control c in root.Controls)foreach(Control nested in All(c))yield return nested;}
    static object Call(string type,string method,params object[] values){return product.GetType("Station_System."+type,true).GetMethods(Flags).Single(x=>x.Name==method&&x.GetParameters().Length==values.Length).Invoke(null,values);}
    static Form Designer(Type type)
    {
        var form=(Form)FormatterServices.GetUninitializedObject(type);var constructor=type.BaseType.GetConstructor(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,Type.EmptyTypes,null);
        var init=new DynamicMethod("DesignerOnly",typeof(void),new[]{typeof(object)},type,true);var il=init.GetILGenerator();il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Castclass,type.BaseType);il.Emit(OpCodes.Call,constructor);il.Emit(OpCodes.Ret);
        ((Action<object>)init.CreateDelegate(typeof(Action<object>)))(form);type.GetMethod("InitializeComponent",Flags).Invoke(form,null);
        var handlers=(EventHandlerList)typeof(Component).GetProperty("Events",Flags).GetValue(form,null);
        foreach(string name in new[]{"EVENT_LOAD","EVENT_SHOWN"}){object key=typeof(Form).GetField(name,Flags).GetValue(null);Delegate old=handlers[key];if(old!=null)handlers.RemoveHandler(key,old);}
        return form;
    }
    static object Measure(Action operation)
    {
        layouts=invalidations=sizes=0;var stopwatch=Stopwatch.StartNew();operation();stopwatch.Stop();return new{elapsedMs=stopwatch.Elapsed.TotalMilliseconds,layoutEvents=layouts,invalidations=invalidations,sizeChanges=sizes};
    }
    [STAThread] static int Main(string[] args)
    {
        string runtime=args[0];AppDomain.CurrentDomain.AssemblyResolve+=delegate(object s,ResolveEventArgs e){string p=Path.Combine(runtime,new AssemblyName(e.Name).Name+".dll");return File.Exists(p)?Assembly.LoadFrom(p):null;};
        try
        {
            product=Assembly.LoadFrom(Path.Combine(runtime,"PetroX.exe"));Call("PetroXDpi","InitializeApplication");Application.EnableVisualStyles();
            var data=Assembly.LoadFrom(Path.Combine(runtime,"dataAcess.dll"));data.GetType("dataAcess.BaseForm").GetField("BeforeDisplayLoad",Flags).SetValue(null,new Action<Form>(delegate{throw new Exception("Database lifecycle prohibited");}));
            using(var host=new Form{ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,Location=new Point(-30000,-30000),Opacity=0,ClientSize=new Size(1280,640)})
            using(var form=Designer(data.GetType("dataAcess.forms.frmSpending",true)))
            {
                form.TopLevel=false;form.FormBorderStyle=FormBorderStyle.None;host.Controls.Add(form);form.Dock=DockStyle.Fill;IntPtr fh=form.Handle;foreach(Control c in All(form)){IntPtr ch=c.Handle;}
                host.Show();typeof(Control).GetMethod("SetState",Flags).Invoke(form,new object[]{2,true});ShowWindow(form.Handle,4);Application.DoEvents();
                Call("PetroXDisplay","Apply",form);form.PerformLayout();Application.DoEvents();
                if(args.Length>2)using(var preview=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(preview,form.ClientRectangle);preview.Save(args[2]);}
                foreach(Control c in All(form)){c.Layout+=delegate{layouts++;};c.Invalidated+=delegate{invalidations++;};c.SizeChanged+=delegate{sizes++;};}
                var field=All(form).OfType<TextBoxBase>().First(x=>x.Name=="txtAmount");
                var bounds=All(form).ToDictionary(x=>x,x=>x.Bounds);
                object layout=Measure(delegate{for(int i=0;i<20;i++){foreach(var table in All(form).OfType<TableLayoutPanel>().ToArray())table.PerformLayout();Application.DoEvents();}});
                object enabled=Measure(delegate{for(int i=0;i<20;i++){field.Enabled=!field.Enabled;Application.DoEvents();}});
                int drift=bounds.Count(x=>x.Key.Bounds!=x.Value);
                var grid=All(form).OfType<DataGridView>().First();var originalParent=grid.Parent;
                // Replace only the probe grid so business selection callbacks never run.
                var synthetic=new DataGridView{Dock=grid.Dock,Bounds=grid.Bounds,Name="probeGrid"};
                if(originalParent is TableLayoutPanel){var table=(TableLayoutPanel)originalParent;var cell=table.GetCellPosition(grid);int cs=table.GetColumnSpan(grid),rs=table.GetRowSpan(grid);table.Controls.Remove(grid);table.Controls.Add(synthetic,cell.Column,cell.Row);table.SetColumnSpan(synthetic,cs);table.SetRowSpan(synthetic,rs);}else{originalParent.Controls.Remove(grid);originalParent.Controls.Add(synthetic);}
                grid.Dispose();IntPtr sh=synthetic.Handle;Call("PetroXDisplay","Apply",synthetic);synthetic.Layout+=delegate{layouts++;};synthetic.Invalidated+=delegate{invalidations++;};synthetic.SizeChanged+=delegate{sizes++;};Application.DoEvents();
                object binding=Measure(delegate{for(int i=0;i<10;i++){var table=new DataTable();for(int col=0;col<12;col++)table.Columns.Add("Column"+col,typeof(string));for(int row=0;row<20;row++)table.Rows.Add(Enumerable.Range(0,12).Select(x=>(object)(row+"/"+x)).ToArray());synthetic.DataSource=table;Application.DoEvents();}});
                string json=new JavaScriptSerializer().Serialize(new{layoutPasses=layout,enabledChanges=enabled,gridRefreshes=binding,driftedControls=drift,databaseAccess=false,personalSettingsWritten=false});
                File.WriteAllText(args[1],json);Console.WriteLine(json);
            }
            return 0;
        }
        catch(Exception error){Console.WriteLine(error);return 1;}
    }
}
