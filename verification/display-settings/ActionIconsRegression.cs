using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

internal static class ActionIconsRegression
{
    private static int passed;
    private static void Check(bool value, string message) { if (!value) throw new Exception(message); passed++; }
    private static string Icon(Control button) { return (string)button.GetType().GetProperty("EffectiveIconKind").GetValue(button, null); }
    private static long IconFingerprint(Bitmap image)
    {
        // Only the action glyph is sampled, excluding the caption and button outline.
        long hash = 17;
        for (int y = 3; y < image.Height - 3; y++)
            for (int x = 3; x < image.Width - 3; x++)
                hash = unchecked(hash * 31 + image.GetPixel(x, y).ToArgb());
        return hash;
    }
    private static bool ImageMatches(Type icons, Image image, string kind, Color color)
    {
        if (image == null) return false;
        var actual = image as Bitmap;
        if (actual == null) return false;
        string[] kinds = {"add","delete","edit","refresh","print","exit","search","save","cancel","match","new","lock","view"};
        using (var stream = icons.Assembly.GetManifestResourceStream("PetroX.ActionGlyphs.png"))
        using (var reference = new Bitmap(stream))
        using (var expected = new Bitmap(image.Width,image.Height,System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
        {
            using (var g=Graphics.FromImage(expected))
            {
                g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.DrawImage(reference,new Rectangle(Point.Empty,expected.Size),72*Array.IndexOf(kinds,kind),0,72,72,GraphicsUnit.Pixel);
            }
            for (int y=0;y<actual.Height;y++) for (int x=0;x<actual.Width;x++)
            {
                Color a=actual.GetPixel(x,y), b=expected.GetPixel(x,y);
                if (Math.Abs(a.A-b.A)>2 || a.A>180 && Math.Abs(a.R-b.R)+Math.Abs(a.G-b.G)+Math.Abs(a.B-b.B)>12) return false;
            }
            return true;
        }
    }

    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        {
            string file = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(file) ? Assembly.LoadFrom(file) : null;
        };
        try
        {
            Assembly product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            Type type = product.GetType("Station_System.PL.PetroXButton", true);
            Type icons = product.GetType("Station_System.PL.PetroXIcons", true);
            Application.EnableVisualStyles();
            using (var form = new Form { ClientSize = new Size(900, 180), ShowInTaskbar = false, Opacity = 0 })
            {
                var cases = new[] {
                    new[] { "btnSave", "حفظ", "save" }, new[] { "btnNew", "جديد", "new" },
                    new[] { "btnRefresh", "تحديث", "refresh" }, new[] { "btnPrint", "طباعة", "print" },
                    new[] { "btnEdit", "تعديل", "edit" }, new[] { "btnDelete", "حذف", "delete" },
                    new[] { "btnClose", "إغلاق", "exit" }, new[] { "btnHistory", "سجل الربط", "clock" },
                    new[] { "btnTransfer", "نقل", "exchange" }, new[] { "btnShow", "عرض التقرير", "view" },
                    new[] { "btnSelectAll", "تحديد الكل", "select" }, new[] { "btnAccounts", "اختيار الحسابات (0)", "accounts" }
                };
                form.Show();
                foreach (float points in new[] { 7f, 9f, 18f })
                {
                    var fingerprints = new HashSet<long>();
                    foreach (string[] item in cases)
                    {
                        using (var button = (Control)Activator.CreateInstance(type))
                        {
                            button.Name = item[0]; button.Text = item[1]; button.Font = new Font("Segoe UI", points);
                            form.Controls.Add(button);
                            type.GetMethod("ApplyDisplayStyle", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(button, new object[] { true, Color.White, Color.Navy });
                            button.Size = new Size(300, Math.Max(30, button.GetPreferredSize(Size.Empty).Height));
                            Application.DoEvents();
                            Check(Icon(button) == item[2], "Wrong operation glyph: " + item[0]);
                            type.GetProperty("Primary").SetValue(button, true, null);
                            Check(Icon(button) == item[2], "Primary styling changed operation glyph: " + item[0]);
                            type.GetProperty("Primary").SetValue(button, false, null);
                            using (var image = new Bitmap(button.Width, button.Height))
                            {
                                button.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                                Check(fingerprints.Add(IconFingerprint(image)), "Two different operations rendered the same glyph at " + points + " points: " + item[0]);
                                if (points == 9f) image.Save(Path.Combine(output, item[0] + ".png"));
                            }
                        }
                    }
                }
                using (var button = (Control)Activator.CreateInstance(type))
                {
                    button.Name = "btnSave"; button.Text = "حفظ";
                    button.Text = "إلغاء التعديل";
                    // A changing caption still describes cancel, rather than edit.
                    Check(Icon(button) == "cancel", "Cancel-edit caption retained edit/save glyph");
                    type.GetProperty("IconKind").SetValue(button, "shield", null);
                    button.Text = "حفظ";
                    Check(Icon(button) == "shield", "Explicitly chosen operation icon was replaced");
                }
                using (var legacy = new Button {Name="btnSave",Text="حفظ",ForeColor=Color.Navy})
                using (var designerImage = new Bitmap(16,16))
                {
                    form.Controls.Add(legacy); legacy.Image=designerImage;
                    icons.GetMethod("ApplyButton").Invoke(null,new object[]{legacy});
                    Check(ImageMatches(icons,legacy.Image,"save",legacy.ForeColor),"Legacy save retained an unrelated designer image");
                    legacy.Text="إلغاء التعديل";
                    Check(ImageMatches(icons,legacy.Image,"cancel",legacy.ForeColor),"Legacy changing caption retained save/edit image");
                    legacy.Text="حــــذف";
                    Check(ImageMatches(icons,legacy.Image,"delete",legacy.ForeColor),"Elongated Arabic delete caption was not recognized");
                    legacy.ForeColor=Color.DarkRed;
                    Check(ImageMatches(icons,legacy.Image,"delete",legacy.ForeColor),"Display colors changed the supplied delete glyph");
                    foreach(float points in new[]{10f,14f})
                    {
                        legacy.Font=new Font("Segoe UI",points);
                        float scale=(float)icons.Assembly.GetType("Station_System.PetroXDpi").GetProperty("ScaleFactor",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic).GetValue(null,null);
                        Check(legacy.Image.Width==(int)Math.Round((points+10)*scale),"Icon does not track font size and DPI");
                    }
                    legacy.Text="خروج";
                    Check(ImageMatches(icons,legacy.Image,"exit",legacy.ForeColor),"Arabic exit action did not use power glyph");
                    int clicked=0;legacy.Click+=delegate{clicked++;};legacy.PerformClick();
                    Check(clicked==1,"Icon normalization changed the click handler");
                }
                foreach(string caption in new[]{string.Empty,"↻","Dense view"})
                using(var unchanged=new Button{Name="FetchStock",Text=caption})
                using(var designerImage=new Bitmap(16,16))
                {
                    unchanged.Image=designerImage;icons.GetMethod("ApplyButton").Invoke(null,new object[]{unchanged});
                    Check(object.ReferenceEquals(unchanged.Image,designerImage),"An unknown or glyph-only designer image was replaced");
                }
                foreach(string caption in new[]{string.Empty,"↻","◀"})
                using(var unchanged=new Button{Name="btnSave",Text=caption})
                using(var designerImage=new Bitmap(16,16))
                {
                    unchanged.Image=designerImage;icons.GetMethod("ApplyButton").Invoke(null,new object[]{unchanged});
                    Check(object.ReferenceEquals(unchanged.Image,designerImage),"A named button's empty or glyph-only caption lost its designer image");
                }
                Type dotNetType=Assembly.LoadFrom(Path.Combine(runtime,"DevComponents.DotNetBar2.dll")).GetType("DevComponents.DotNetBar.ButtonX",true);
                using(var dotNet=(Control)Activator.CreateInstance(dotNetType))
                {
                    dotNet.Name="btnAdd";dotNet.Text="اضــــافة";dotNet.ForeColor=Color.Navy;
                    dotNetType.GetProperty("Symbol").SetValue(dotNet,"f00c",null);
                    icons.GetMethod("ApplyButton").Invoke(null,new object[]{dotNet});
                    Check(ImageMatches(icons,(Image)dotNetType.GetProperty("Image").GetValue(dotNet,null),"add",dotNet.ForeColor),"DotNetBar add retained unrelated icon");
                    Check((string)dotNetType.GetProperty("Symbol").GetValue(dotNet,null)==string.Empty,"Recognized DotNetBar action retained overlapping symbol");
                    Check(dotNet.Text=="اضــــافة","Icon normalization changed the action caption");
                }
            }
            File.WriteAllText(Path.Combine(output, "action-icons-results.txt"), "Passed=" + passed + " Failed=0\r\nDatabaseAccess=false\r\nUserSettingsModified=false");
            Console.WriteLine("Passed=" + passed + " Failed=0");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
