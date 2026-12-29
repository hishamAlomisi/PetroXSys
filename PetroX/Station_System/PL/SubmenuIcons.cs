using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MediaColor = System.Windows.Media.Color;
using MediaPen = System.Windows.Media.Pen;
using MediaPoint = System.Windows.Point;

namespace Station_System.PL
{
    internal static class SubmenuIcons
    {
        // The menu name stays stable across caption changes and is also used by permissions.
        private sealed class Icon
        {
            internal readonly Geometry Outline, Detail;
            internal readonly bool Badge;
            internal readonly Tone Accent;
            internal Icon(string outline, string detail, Tone accent = Tone.Blue, bool badge = true)
            {
                Outline = Geometry.Parse(outline);
                Detail = Geometry.Parse(detail);
                Outline.Freeze();
                Detail.Freeze();
                Badge = badge;
                Accent = accent;
            }
        }

        private enum Tone { Blue, Mint, Gold, Violet }
        private const string Receipt = "M4,3 H18 V21 L15,19 12,21 9,19 6,21 4,19 Z M7,7 H15 M7,11 H12";
        private const string Journal = "M4,3 H19 V21 H5 Q3,21 3,19 V5 Q3,3 5,3 M7,3 V20 M10,7 H16 M10,11 H15";
        private const string Cash = "M2,5 H20 V17 H2 Z M3,9 Q6,9 6,6 M16,6 Q16,9 19,9 M8,11 A3,3 0 1 0 14,11 A3,3 0 1 0 8,11";
        private const string Coins = "M3,7 A6,3 0 1 0 15,7 A6,3 0 1 0 3,7 M3,7 V15 C3,19 15,19 15,15 V7 M3,11 C4,15 14,15 15,11";
        private const string Safe = "M3,4 H19 V19 H3 Z M6,19 V21 M16,19 V21 M6,8 H9 M6,12 H8 M11,10 A2.5,2.5 0 1 0 16,10 A2.5,2.5 0 1 0 11,10";
        private const string Person = "M6,7 A4,4 0 1 0 14,7 A4,4 0 1 0 6,7 M2,20 V18 C2,11 17,11 17,18 V20 Z";
        private const string Team = "M3,7 A3,3 0 1 0 9,7 A3,3 0 1 0 3,7 M13,6 A2.6,2.6 0 1 0 18.2,6 A2.6,2.6 0 1 0 13,6 M1,18 V16 C1,10 12,10 12,16 V18 Z M14,11 Q20,10 21,16";
        private const string Report = "M4,2 H14 L19,7 V21 H4 Z M14,2 V7 H19 M7,16 V13 M10,16 V10 M13,16 V12";
        private const string Stock = "M2,8 L11,3 20,8 11,13 Z M2,8 V16 L11,21 20,16 V8 M11,13 V21 M7,5 L16,10";
        private const string Pump = "M3,20 V4 H13 V20 M2,20 H15 M5.5,7 H10.5 V11 H5.5 Z M13,10 Q16,10 16,13 V16 Q16,19 19,18 V9 L16,5";
        private const string Tank = "M3,7 C3,2 18,2 18,7 V17 C18,22 3,22 3,17 Z M3,7 C3,11 18,11 18,7 M5,20 V22 M16,20 V22";
        private const string Sliders = "M3,6 H8 M12,6 H20 M3,12 H13 M17,12 H20 M3,18 H6 M10,18 H20 M8,4 H12 V8 H8 Z M13,10 H17 V14 H13 Z M6,16 H10 V20 H6 Z";
        private const string Screen = "M2,3 H21 V16 H2 Z M11,16 V20 M7,21 H15";
        private const string Database = "M3,6 A7.5,3 0 1 0 18,6 A7.5,3 0 1 0 3,6 M3,6 V17 C3,22 18,22 18,17 V6 M3,11 C3,16 18,16 18,11";
        private const string Branch = "M8,2 H14 V7 H8 Z M11,7 V11 M4,15 V11 H18 V15 M1,15 H7 V21 H1 Z M15,15 H21 V21 H15 Z";
        private const string Shield = "M11,2 L20,6 19,13 Q17,18 11,22 Q4,18 3,13 L2,6 Z";
        private const string Scale = "M11,3 V20 M6,21 H16 M3,6 H19 M5,7 L2,13 H8 Z M17,7 L14,13 H20 Z";
        private const string Dashboard = "M3,3 H10 V10 H3 Z M14,3 H21 V8 H14 Z M3,14 H10 V21 H3 Z M14,12 H21 V21 H14 Z";
        private const string Folder = "M2,6 Q2,4 4,4 H9 L11,7 H21 V19 H2 Z";
        private const string Card = "M2,5 H21 V18 H2 Z M5,10 A2,2 0 1 0 9,10 A2,2 0 1 0 5,10 M4,15 Q7,11 10,15 M13,9 H18 M13,12 H16";
        private const string Lock = "M4,10 H18 V21 H4 Z M7,10 V7 A4,4 0 1 1 15,7 V10 M11,14 V17";
        private const string Clipboard = "M7,4 H3 V21 H19 V4 H15 M8,2 H14 V6 H8 Z M7,10 H15 M7,14 H12";
        private const string Tag = "M2,11 L11,2 H20 V11 L11,20 Z M14,6 A1,1 0 1 0 16,6 A1,1 0 1 0 14,6";

        // Small action marks occupy the lower corner, leaving the main silhouette legible at menu size.
        private const string In = "M18,14 V22 M14.5,18.5 L18,22 21.5,18.5";
        private const string Out = "M18,22 V14 M14.5,17.5 L18,14 21.5,17.5";
        private const string Plus = "M14,18 H22 M18,14 V22";
        private const string Check = "M14,18 L17,21 22,15";
        private const string Equal = "M14,16 H22 M14,20 H22";
        private const string Bars = "M14,21 V18 M18,21 V15 M22,21 V12";
        private const string Chart = "M13,21 L16,17 18.5,19 22,14";
        private const string Lines = "M14,15 H22 M14,18 H22 M14,21 H19";
        private const string Info = "M18,17 V21 M18,14 V14.4";
        private const string PersonMark = "M16,15 A2,2 0 1 0 20,15 A2,2 0 1 0 16,15 M14,22 C14,17 22,17 22,22";
        private const string Key = "M14,16 A2.5,2.5 0 1 0 19,16 A2.5,2.5 0 1 0 14,16 M18.5,18 L22,21.5 M20,20 L21.5,18.5";
        private const string Clock = "M13.5,18 A4.5,4.5 0 1 0 22.5,18 A4.5,4.5 0 1 0 13.5,18 M18,15.5 V18 L20,19";
        private const string Return = "M17,14 L13.5,17.5 17,20.5 M14,17.5 H19 Q22,17.5 22,21";
        private const string Transfer = "M13,15.5 H22 L20,13 M22,20 H13 L15.5,22.5";
        private const string Drop = "M18,13 C17,16 14.5,17.5 14.5,19.5 A3.5,3 0 1 0 21.5,19.5 C21.5,17.5 19,16 18,13 Z";
        private const string Refresh = "M21.8,16 A4,4 0 1 0 22,19 M22,13 V16.5 H18.5";
        private const string Gear = "M18,14 A4,4 0 1 0 18,22 A4,4 0 1 0 18,14 M18,16.8 A1.2,1.2 0 1 0 18,19.2 A1.2,1.2 0 1 0 18,16.8 M18,12.7 V14 M18,22 V23 M12.7,18 H14 M22,18 H23";
        private const string ShieldMark = "M18,13 L22,15 21.5,19 Q20,21 18,22.5 Q14.5,20.5 14,18 L14,15 Z";
        private const string Money = "M20.5,15.5 Q16,13 15.5,16.5 Q15.5,18 18.5,18 Q21,18 20.5,20 Q19.5,22.5 15.5,20.8 M18,13 V22.5";
        private const string Search = "M13.5,16.5 A3,3 0 1 0 19.5,16.5 A3,3 0 1 0 13.5,16.5 M19,19 L22,22";
        private const string BranchMark = "M18,13 V16 M14.5,20 V17 H21.5 V20 M13,20 H16 V22 H13 Z M20,20 H23 V22 H20 Z";
        private const string Calendar = "M13.5,15 H22.5 V22 H13.5 Z M14,17.5 H22 M16,13 V16 M20,13 V16";
        private const string Pencil = "M14,21 L14.8,18.1 20.3,12.6 22.5,14.8 17,20.3 Z";
        private const string Bell = "M14,19.5 H22 L21,18 V16.5 A3,3 0 0 0 15,16.5 V18 Z M17,22 H19";
        private const string Limit = "M14,14 H22 M18,22 V16 M15.5,18.5 L18,16 20.5,18.5";

        private static readonly Dictionary<string,Icon> commands = new Dictionary<string,Icon>(StringComparer.Ordinal)
        {
            // Station operations and tank movements
            ["شاشةالمبيعات3ToolStripMenuItem"] = new Icon(Receipt, "M9,15 H12 M15,11 L11.5,16 H15 L13,20 20,13.5 H16 L18,10 Z",Tone.Mint,false),
            ["فاتورةمرتجعمبيعاتToolStripMenuItem"] = new Icon(Receipt,Return,Tone.Gold),
            ["شاشةتسويةالمخزونToolStripMenuItem"] = new Icon(Stock,Equal,Tone.Mint),
            ["الخدماتToolStripMenuItem"] = new Icon(Pump,Gear),
            ["فاتورةشراءمشتقاتنفطيةToolStripMenuItem"] = new Icon(Receipt,Drop,Tone.Gold),
            ["فاتورةتوريدمشتقاتنفطيةToolStripMenuItem"] = new Icon("M2,5 H13 V16 H2 Z M13,9 H17 L21,13 V16 H13 M4,17 A2,2 0 1 0 8,17 A2,2 0 1 0 4,17 M15,17 A2,2 0 1 0 19,17 A2,2 0 1 0 15,17", "M6,13 V7 M4,9 L6,7 8,9",Tone.Mint,false),
            ["فاتورةصرفمشتقاتToolStripMenuItem"] = new Icon(Pump,Out,Tone.Gold),
            ["فاتورةالمشترياتوالتوريدToolStripMenuItem"] = new Icon(Receipt,In,Tone.Gold),
            ["اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem"] = new Icon(Tag,Pencil,Tone.Gold),
            ["رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem"] = new Icon(Stock,Plus,Tone.Mint),
            ["العملياتاليوميةToolStripMenuItem"] = new Icon(Pump,Money,Tone.Mint),
            ["تهيئةنظامالمحطاتToolStripMenuItem"] = new Icon(Pump,Gear,Tone.Violet),
            ["tanksSetupToolStripMenuItem"] = new Icon(Tank,Gear,Tone.Violet),
            ["tankTransferToolStripMenuItem"] = new Icon(Tank,Transfer),
            ["branchMaterialIssueToolStripMenuItem"] = new Icon(Branch,Out,Tone.Gold),
            ["branchMaterialReceiptToolStripMenuItem"] = new Icon(Branch,In,Tone.Mint),
            ["tankConsumptionStartToolStripMenuItem"] = new Icon(Tank,"M15,13.5 L22,18 15,22.5 Z",Tone.Mint),
            ["tankBalanceToolStripMenuItem"] = new Icon(Tank,Equal,Tone.Mint),
            ["تقريرحركةالمبيعاتToolStripMenuItem"] = new Icon(Report,Out,Tone.Mint),
            ["تقريرحركةالمشترياتToolStripMenuItem"] = new Icon(Report,In,Tone.Gold),
            ["تقريرعامالحركةاليوميةToolStripMenuItem"] = new Icon(Report,Calendar),
            ["تقريرالمخزونToolStripMenuItem"] = new Icon(Stock,Bars),
            ["تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem"] = new Icon(Report,Money,Tone.Gold),
            ["tankQuantityReportToolStripMenuItem"] = new Icon(Tank,Bars),
            ["اضافةكميةاماناتجديدةToolStripMenuItem"] = new Icon(Shield,In,Tone.Mint),
            ["صرفكميةمنالاماناتToolStripMenuItem"] = new Icon(Shield,Out,Tone.Gold),
            ["تقاريرالاماناتToolStripMenuItem"] = new Icon(Shield,Bars),

            // Accounts, currency, vouchers and financial reports
            ["دليلالحساباتToolStripMenuItem"] = new Icon(Journal,Search),
            ["toolStripMenuItem15"] = new Icon(Journal,Info),
            ["toolStripMenuItem16"] = new Icon(Scale,Check,Tone.Mint),
            ["toolStripMenuItem17"] = new Icon(Journal,Limit,Tone.Gold),
            ["toolStripMenuItem5"] = new Icon(Shield,Key,Tone.Gold),
            ["مجموعاتالحساباتToolStripMenuItem"] = new Icon(Journal,BranchMark,Tone.Violet),
            ["دليلالصناديقToolStripMenuItem"] = new Icon(Safe,Search),
            ["جردالصناديقToolStripMenuItem"] = new Icon(Safe,Check,Tone.Mint),
            ["شراءالعملاتToolStripMenuItem"] = new Icon(Coins,In,Tone.Mint),
            ["بيعالعملاتToolStripMenuItem"] = new Icon(Coins,Out,Tone.Gold),
            ["تقاريرالبيعوالشراءToolStripMenuItem"] = new Icon(Coins,Bars),
            ["دليلالعملاتToolStripMenuItem"] = new Icon(Coins,Search),
            ["سندقبضعملاءToolStripMenuItem"] = new Icon(Receipt,In,Tone.Mint),
            ["سندصرفعملاءToolStripMenuItem"] = new Icon(Receipt,Out,Tone.Gold),
            ["multiSpendingToolStripMenuItem"] = new Icon(Receipt,Out,Tone.Gold),
            ["القيودالبسيطةToolStripMenuItem"] = new Icon(Journal,Pencil),
            ["القيودالمزدوجةToolStripMenuItem"] = new Icon(Journal,Transfer,Tone.Violet),
            ["رصيدافتتاحيToolStripMenuItem"] = new Icon(Scale,Plus,Tone.Mint),
            ["تقاريرالسنداتToolStripMenuItem"] = new Icon(Receipt,Bars),
            ["كشفحسابToolStripMenuItem"] = new Icon(Report,Lines),
            ["نقديةالصندوقToolStripMenuItem"] = new Icon(Safe,Money,Tone.Mint),
            ["تقريردفترالاستاذالعامToolStripMenuItem"] = new Icon(Journal,Lines),
            ["تقريرالأرصدةالشهريةللحساباتToolStripMenuItem"] = new Icon(Scale,Calendar),
            ["toolStripMenuItem2"] = new Icon(Folder,Clock,Tone.Violet),
            ["تقريرفوارقصرفالعملاتToolStripMenuItem"] = new Icon(Report,Transfer),
            ["ميزانالمراجعةToolStripMenuItem"] = new Icon(Scale,Search),
            ["قيودالاقفالToolStripMenuItem"] = new Icon(Scale,Chart,Tone.Mint),
            ["قائمةالمركزالماليToolStripMenuItem"] = new Icon(Scale,Lines),
            ["فوارقصرفالعملاتToolStripMenuItem"] = new Icon(Coins,Transfer,Tone.Gold),
            ["قيودالإقفالToolStripMenuItem"] = new Icon(Journal,ShieldMark,Tone.Violet),
            ["مخططالاحصائياتلحركةالحساباتToolStripMenuItem"] = new Icon(Report,Chart,Tone.Mint),

            // Branches, staff and access control
            ["branchDirectoryToolStripMenuItem"] = new Icon(Team,BranchMark,Tone.Violet),
            ["userBranchesToolStripMenuItem"] = new Icon(Team,BranchMark,Tone.Violet),
            ["branchVouchersToolStripMenuItem"] = new Icon(Journal,BranchMark,Tone.Violet),
            ["branchSpendingToolStripMenuItem"] = new Icon(Journal,Transfer,Tone.Gold),
            ["branchReceivingToolStripMenuItem"] = new Icon(Journal,Transfer,Tone.Mint),
            ["branchJournalToolStripMenuItem"] = new Icon(Journal,Transfer,Tone.Violet),
            ["ادارةالفروعToolStripMenuItem"] = new Icon(Team,Gear),
            ["دليلمجموعاتالمستخدمينToolStripMenuItem"] = new Icon(Team,Gear),
            ["دليلالمستخدمينToolStripMenuItem"] = new Icon(Person,Gear),
            ["الصلاحياتToolStripMenuItem"] = new Icon(Person,ShieldMark,Tone.Violet),
            ["toolStripMenuItem18"] = new Icon(Screen,Clock),
            ["تغييركلمةالمرورToolStripMenuItem"] = new Icon(Lock,Key,Tone.Gold),
            ["تسجيلالخروجToolStripMenuItem"] = new Icon("M12,3 H4 V21 H12", "M9,12 H22 M17,7 L22,12 17,17",Tone.Gold,false),
            ["toolStripMenuItem20"] = new Icon(Card,Search),
            ["معلوماتشخصيةToolStripMenuItem"] = new Icon(Card,PersonMark),
            ["قفلالعملياتToolStripMenuItem"] = new Icon(Lock,Check,Tone.Gold),
            ["sssToolStripMenuItem"] = new Icon(Journal,PersonMark),
            ["dssdToolStripMenuItem"] = new Icon(Report,PersonMark),

            // Configuration, databases and system tools
            ["basicSystemSettingsToolStripMenuItem"] = new Icon(Sliders,JournalMark,Tone.Violet),
            ["displaySettingsToolStripMenuItem"] = new Icon(Screen,"M14,16 H22 M16,14 V18 M14,20 H22 M20,18 V22",Tone.Violet),
            ["reportHeaderSettingsToolStripMenuItem"] = new Icon(Report,Pencil,Tone.Violet),
            ["dashboardItemsToolStripMenuItem"] = new Icon(Dashboard,Gear,Tone.Violet),
            ["dashboardPermissionsToolStripMenuItem"] = new Icon(Dashboard,ShieldMark,Tone.Violet),
            ["accountNotificationsToolStripMenuItem"] = new Icon(Journal,Bell,Tone.Gold),
            ["الاعداداتالعامةللنظامToolStripMenuItem"] = new Icon(Sliders,Gear,Tone.Violet),
            ["الاعداداتToolStripMenuItem"] = new Icon(Sliders,Check,Tone.Mint),
            ["اعداداتالفروعToolStripMenuItem"] = new Icon(Team,Pencil),
            ["عرضالمكوناتToolStripMenuItem"] = new Icon(Screen,BranchMark),
            ["تحديثالبياناتToolStripMenuItem"] = new Icon(Database,Refresh,Tone.Mint),
            ["sQLQUERYToolStripMenuItem"] = new Icon(Database,"M16,15 L13,18 16,21 M20,15 L23,18 20,21",Tone.Violet),
            ["toolStripMenuItem7"] = new Icon("M2,5 H22 V19 H2 Z","M3,6 L12,13 21,6",Tone.Mint,false),
            ["تحديثالبياناتToolStripMenuItem1"] = new Icon(Sliders,Refresh,Tone.Mint),
            ["dashBourdToolStripMenuItem"] = new Icon(Dashboard,Chart,Tone.Mint),
            ["fffToolStripMenuItem"] = new Icon(Screen,Search),
            ["tS_new"] = new Icon(Database,Plus,Tone.Mint),
            ["tS_open"] = new Icon(Database,"M14,14 L17,17 M17,13 L20,16 M13.5,17.5 L17,14 21,18 18.5,20.5 Q16.5,22 15,20.5 Z M19.5,21 L22,23",Tone.Mint),
            ["tS_Save"] = new Icon(Database,Check,Tone.Mint),
            ["tS_Backup"] = new Icon(Database,Out),
            ["tS_restor"] = new Icon(Database,Return,Tone.Mint),
            ["ts_Db"] = new Icon(Database,Info),
            ["serverType"] = new Icon(Screen,BranchMark,Tone.Violet),
            ["تستToolStripMenuItem"] = new Icon(Clipboard,Check,Tone.Mint)
        };

        private const string JournalMark = "M14,14 H22 V22 H14 Z M16.5,14 V22 M18.5,17 H20";
        private static readonly Dictionary<(string name, int size, bool dark),Bitmap> images =
            new Dictionary<(string, int, bool),Bitmap>();

        internal static void Apply(ToolStripMenuItem parent, int size, bool dark)
        {
            if (parent.DropDownItems.Count == 0) return;
            foreach (var child in parent.DropDownItems.OfType<ToolStripMenuItem>())
            {
                child.Image = GetImage(child, size, dark);
                child.ImageScaling = ToolStripItemImageScaling.None;
                Apply(child,size,dark);
            }
        }

        internal static System.Drawing.Image GetImage(ToolStripMenuItem item, int size, bool dark)
        {
            if (!commands.TryGetValue(item.Name, out var icon)) return item.Image;
            var key = (item.Name, size, dark);
            if (!images.TryGetValue(key, out var image))
            {
                image = Render(icon, size, dark);
                images.Add(key, image);
            }
            return image;
        }

        private static SolidColorBrush Brush(uint rgb)
        {
            return new SolidColorBrush(MediaColor.FromRgb((byte)(rgb >> 16),(byte)(rgb >> 8),(byte)rgb));
        }

        private static MediaPen Stroke(uint rgb,double weight) => new MediaPen(Brush(rgb),weight)
        {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round
        };

        private static Bitmap Render(Icon icon,int size,bool dark)
        {
            uint primary = dark ? 0xDBEBFCu : 0x274967u;
            uint accent;
            switch (icon.Accent)
            {
                case Tone.Mint: accent=dark ? 0x68E3BEu : 0x087659u; break;
                case Tone.Gold: accent=dark ? 0xFFC880u : 0xA24B05u; break;
                case Tone.Violet: accent=dark ? 0xCCB6FFu : 0x6946A1u; break;
                default: accent=dark ? 0x7AD0FFu : 0x176C9Eu; break;
            }
            var drawing = new DrawingVisual();
            using (var dc = drawing.RenderOpen())
            {
                dc.PushTransform(new ScaleTransform(size/24d,size/24d));
                dc.DrawGeometry(null,Stroke(primary,1.65),icon.Outline);
                if (icon.Badge) dc.DrawEllipse(Brush(dark ? 0x203950u : 0xE2EFF5u),null,new MediaPoint(18,18),5.85,5.85);
                dc.DrawGeometry(null,Stroke(accent,1.7),icon.Detail);
                dc.Pop();
            }
            var source = new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);
            source.Render(drawing);
            var bitmap = new Bitmap(size,size,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            var data = bitmap.LockBits(new Rectangle(0,0,size,size),ImageLockMode.WriteOnly,bitmap.PixelFormat);
            try { source.CopyPixels(System.Windows.Int32Rect.Empty,data.Scan0,data.Stride*size,data.Stride); }
            finally { bitmap.UnlockBits(data); }
            return bitmap;
        }
    }
}
