using System;
using System.Collections;
using System.IO;
using System.Linq;
using dataAcess.Presentation;
using Forms=System.Windows.Forms;

internal static partial class MenuLayoutRegression
{
    private static void NativeScreenRollbackCases(string output)
    {
        Check(product.GetType("Station_System.WpfRecordScreen",false)==null,"generic WPF screen conversion is removed from the executable");
        var preferenceType=TypeOf("GridLayoutStore");
        var store=preferenceType.GetField("DirectoryPath",flags);
        object original=store.GetValue(null);
        string temporary=Path.Combine(output,"column-settings");
        Directory.CreateDirectory(temporary);store.SetValue(null,temporary);
        var sizes=(IDictionary)TypeOf("PetroXDpiDesignSizes").GetField("Sizes",flags).GetValue(null);
        int restored=0;
        try
        {
            foreach(string fullname in sizes.Keys.Cast<string>().OrderBy(name=>name))
            {
                if(!fullname.StartsWith("Station_System.") && !fullname.StartsWith("dataAcess.forms."))continue;
                var type=fullname.StartsWith("dataAcess.") ? typeof(dataAcess.BaseForm).Assembly.GetType(fullname) : product.GetType(fullname);
                if(type==null || type.GetMethod("InitializeComponent",flags)==null || type.GetInterface("IRecordPageHost")!=null)continue;
                string name=type.Name;
                if(name=="frm_login" || name=="frm_container" || name.IndexOf("splash",StringComparison.OrdinalIgnoreCase)>=0)continue;
                Console.WriteLine("Restored native screen "+name);
                using(var form=Construct(fullname))
                using(var host=new Forms.Form {ClientSize=new System.Drawing.Size(1280,720),ShowInTaskbar=false,Opacity=0,StartPosition=Forms.FormStartPosition.Manual,Location=new System.Drawing.Point(-30000,-30000)})
                {
                    RemoveBusinessEvents(form);
                    var disposedFlag=type.GetField("reportResourcesDisposed",flags);
                    if(disposedFlag!=null)disposedFlag.SetValue(form,true);
                    var controls=All(form).ToArray();
                    form.TopLevel=false;form.FormBorderStyle=Forms.FormBorderStyle.None;form.WindowState=Forms.FormWindowState.Normal;form.MinimumSize=System.Drawing.Size.Empty;form.Dock=Forms.DockStyle.Fill;host.Controls.Add(form);
                    ShowGeometryOnly(form,host);
                    form.WindowState=Forms.FormWindowState.Normal;form.Bounds=new System.Drawing.Rectangle(System.Drawing.Point.Empty,host.ClientSize);host.PerformLayout();
                    Apply(form,9);Forms.Application.DoEvents();
                    restored++;
                    Check(!All(form).Any(control=>control.Name=="recordWpfScreen" || control.Name=="recordEventSources" || control.Name=="recordLedgerSources"),name+": generic conversion hosts are absent");
                    Check(controls.All(control=>!control.IsDisposed && All(form).Contains(control)),name+": original native controls are retained");
                    bool standalone=new[]{"frmFirstSettings","frm_databaseBackUp","frm_ShowReport"}.Contains(name);
                    Check(All(form).Any(control=>control.Name=="recordFormSurface")!=standalone,name+": previous native layout remains active");
                    if(new[]{"frm_AccountingReport","frm_Users","frmPumps","frmBuies"}.Contains(name))Capture(form,output,name+"-restored");
                    host.Hide();
                }
            }
            Check(restored>40,"registered native screens are restored: "+restored);
            foreach(string name in new[]{"frmDailySalse3","frmReturnsMaterials"})
            using(var form=Construct(name))
            {
                var page=((IRecordPageHost)form).Page;
                var ledger=page.CustomLedger as System.Windows.Forms.Integration.WindowsFormsHost;
                var source=form.GetType().GetField("dgvPumps",flags).GetValue(form);
                Check(ledger!=null && ReferenceEquals(ledger.Child,source),name+": original native editable ledger is restored");
            }
            VerifyRestoredSettingsLayout(output);
            VerifyPreservedMessageButtonText();
            File.WriteAllText(Path.Combine(output,"native-screen-count.txt"),restored.ToString());
        }
        finally{store.SetValue(null,original);}
    }

    private static void VerifyRestoredSettingsLayout(string output)
    {
        using(var form=Construct("frm_BasicSystemSettings"))
        using(var host=new Forms.Form {ClientSize=new System.Drawing.Size(1280,720),ShowInTaskbar=false,Opacity=0,StartPosition=Forms.FormStartPosition.Manual,Location=new System.Drawing.Point(-30000,-30000)})
        {
            RemoveBusinessEvents(form);form.TopLevel=false;form.FormBorderStyle=Forms.FormBorderStyle.None;form.MinimumSize=System.Drawing.Size.Empty;form.Dock=Forms.DockStyle.Fill;host.Controls.Add(form);ShowGeometryOnly(form,host);
            foreach(int width in new[]{1280,900,1600})
            foreach(float font in new[]{9f,14f})
            {
                host.ClientSize=new System.Drawing.Size(width,760);host.PerformLayout();Apply(form,font);Forms.Application.DoEvents();
                var fields=form.Controls.Find("settingsFields",true).Single();
                var surface=form.Controls.Find("recordFormSurface",true).Single();
                var card=(System.Drawing.Rectangle)surface.GetType().GetField("cardBounds",flags).GetValue(surface);
                Check(Math.Abs(card.Width-form.ClientSize.Width*.9)<=2,"preserved basic settings card uses ninety percent of the screen "+width+"/"+font);
                var columns=fields.Controls.Cast<Forms.Control>().GroupBy(control=>control.Left).ToArray();
                Check(columns.Length==2 && columns.SelectMany(column=>column).Select(control=>control.Width).Distinct().Count()==1,"preserved basic settings fields fill two equal columns "+width+"/"+font);
                Check(fields.Controls.Cast<Forms.Control>().All(control=>fields.ClientRectangle.Contains(control.Bounds)),"basic settings fields stay inside their container "+width+"/"+font);
                if(width==1280 && font==9)Capture(form,output,"basic-settings-restored");
            }
            host.Hide();
        }
    }

    private static void VerifyPreservedMessageButtonText()
    {
        var factory=typeof(MessageDialog).GetMethod("CreateButton",flags);
        foreach(float points in new[]{9f,14f,20f})
        foreach(var result in new[]{Forms.DialogResult.OK,Forms.DialogResult.Cancel,Forms.DialogResult.Yes,Forms.DialogResult.No,Forms.DialogResult.Retry,Forms.DialogResult.Ignore,Forms.DialogResult.Abort})
        using(var font=new System.Drawing.Font("Tahoma",points,System.Drawing.FontStyle.Bold))
        using(var button=(Forms.Button)factory.Invoke(null,new object[]{result,Forms.MessageBoxIcon.Question,font}))
        {
            button.Size=new System.Drawing.Size(120,38);
            using(var graphics=button.CreateGraphics())
            {
                var text=Forms.TextRenderer.MeasureText(graphics,button.Text,button.Font,new System.Drawing.Size(int.MaxValue,int.MaxValue),Forms.TextFormatFlags.SingleLine|Forms.TextFormatFlags.NoPrefix|Forms.TextFormatFlags.NoPadding);
                Check(text.Width<=button.ClientSize.Width-button.Padding.Horizontal-8 && text.Height<=button.ClientSize.Height-button.Padding.Vertical-6,"preserved message button text fits its padding "+result+"/"+points);
            }
        }
    }
}
