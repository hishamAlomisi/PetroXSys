using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Media;
using PixelFormat = System.Drawing.Imaging.PixelFormat;
using System.Windows.Media.Imaging;
using W=System.Windows;
using WC=System.Windows.Controls;

namespace Station_System
{
    // Native buttons keep their click/validation/dialog handlers. Their pixels come from the
    // same WPF action templates as ReceiptView and QuickSalesView, at the native window's DPI.
    internal sealed class RecordActionSurface
    {
        private static readonly ConditionalWeakTable<Control,RecordActionSurface> cache=new ConditionalWeakTable<Control,RecordActionSurface>();
        private static readonly Lazy<W.ResourceDictionary> styles = new Lazy<W.ResourceDictionary>(() =>
            (W.ResourceDictionary)W.Application.LoadComponent(
                new Uri("/dataAcess;component/dataAcess/Presentation/RecordStyles.xaml", UriKind.Relative)));
        private readonly WC.Button visual=new WC.Button();
        private Bitmap bitmap;
        private string stamp;
        private RecordActionSurface(Control native){native.Disposed+=(s,e)=>bitmap?.Dispose();}
        internal static bool Paint(Control c,Graphics graphics,bool pressed)
        {
            if(c.Tag is int || !RecordFormLayout.IsInstalled(c.FindForm()) || string.IsNullOrWhiteSpace(c.Text) || c.Width<4 || c.Height<4)return false;
            string kind=PL.PetroXIcons.ButtonKind(c.Name,c.Text);
            if (c.Parent is PetroXLabeledField field && field.LabelControl == c && kind == "add")
            {
                PaintFieldAdd(c, graphics, pressed);
                return true;
            }
            string key;
            switch(kind)
            {
                case "new": case "add":key="Add";break;
                case "delete":key="Remove";break;
                case "save":key="Save";break;
                case "edit":key="Edit";break;
                case "cancel":key="Cancel";break;
                case "exit":key="Exit";break;
                case "refresh":key="Refresh";break;
                case "print":key="Print";break;
                case "search":key="Search";break;
                default:key="Action";break;
            }
            var renderer=cache.GetValue(c,b=>new RecordActionSurface(b));
            var p=PetroXDisplay.Current.Button;
            int dpi = RecordFormLayout.IsReceiptVoucher(c.FindForm()) ? PetroXDpi.SystemDpi : c.DeviceDpi;
            string current=string.Join("|",key,c.Text,c.Size,c.Font.Name,c.Font.Size,dpi,c.Enabled,c.Padding);
            if(current!=renderer.stamp)
            {
                var b=renderer.visual;double scale=dpi/96d;
                b.Style=(W.Style)styles.Value[(key=="Action"?"Edit":key)+"Action"];b.Content=c.Text.Replace("&","");
                if(key=="Action")
                {
                    b.Tag=null;
                    var icon=(c as ButtonBase)?.Image ?? (c as DevComponents.DotNetBar.ButtonX)?.Image ?? PL.PetroXActionTemplate.For(c)?.ImageAt(20);
                    if(icon!=null)
                    {
                        BitmapImage imageSource=new BitmapImage();
                        using(var stream=new System.IO.MemoryStream())
                        {
                            icon.Save(stream,System.Drawing.Imaging.ImageFormat.Png);stream.Position=0;
                            imageSource.BeginInit();imageSource.CacheOption=BitmapCacheOption.OnLoad;imageSource.StreamSource=stream;imageSource.EndInit();imageSource.Freeze();
                        }
                        var panel=new WC.StackPanel{Orientation=WC.Orientation.Horizontal};
                        panel.Children.Add(new WC.Image{Source=imageSource,Width=19,Height=19,Margin=new W.Thickness(0,0,4,0)});
                        panel.Children.Add(new WC.TextBlock{Text=c.Text.Replace("&",""),VerticalAlignment=W.VerticalAlignment.Center});
                        b.Content=panel;
                    }
                }
                else b.ClearValue(W.FrameworkElement.TagProperty);
                b.FontFamily=new System.Windows.Media.FontFamily(c.Font.Name);b.FontSize=c.Font.SizeInPoints*96d/72d;
                b.Resources["ActionIconSize"]=Math.Round(19*b.FontSize/13);
                b.Padding=new W.Thickness(p.PaddingLeft,p.PaddingTop,p.PaddingRight,p.PaddingBottom);
                b.Margin=new W.Thickness(0);b.Width=c.Width/scale;b.Height=c.Height/scale;b.IsEnabled=c.Enabled;
                b.Measure(new W.Size(b.Width,b.Height));b.Arrange(new W.Rect(0,0,b.Width,b.Height));b.UpdateLayout();
                var image=new RenderTargetBitmap(c.Width,c.Height,dpi,dpi,PixelFormats.Pbgra32);
                image.Render(b);
                var replacement=new Bitmap(c.Width,c.Height,PixelFormat.Format32bppPArgb);
                var bits=replacement.LockBits(new Rectangle(Point.Empty,c.Size),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
                try{image.CopyPixels(W.Int32Rect.Empty,bits.Scan0,bits.Stride*c.Height,bits.Stride);}finally{replacement.UnlockBits(bits);}
                renderer.bitmap?.Dispose();renderer.bitmap=replacement;renderer.stamp=current;
            }
            graphics.Clear(RecordFormLayout.Paper);graphics.DrawImageUnscaled(renderer.bitmap,0,0);
            if(pressed || c.Enabled && c.ClientRectangle.Contains(c.PointToClient(Control.MousePosition)))
                using(var brush=new SolidBrush(pressed?System.Drawing.Color.FromArgb(28,0,25,65):System.Drawing.Color.FromArgb(38,255,255,255)))
                using(var path=RecordFormLayout.Round(c.ClientRectangle,7))graphics.FillPath(brush,path);
            if(c.Focused)ControlPaint.DrawFocusRectangle(graphics,Rectangle.Inflate(c.ClientRectangle,-4,-4));
            return true;
        }

        private static void PaintFieldAdd(Control button, Graphics graphics, bool pressed)
        {
            Rectangle bounds = button.ClientRectangle;
            var state = graphics.Save();
            try
            {
                graphics.Clear(RecordFormLayout.Paper);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var top = System.Drawing.Color.FromArgb(234,248,216);
                var bottom = System.Drawing.Color.FromArgb(210,239,181);
                if (button.Enabled && (pressed || bounds.Contains(button.PointToClient(Control.MousePosition))))
                    bottom = pressed ? ControlPaint.Dark(bottom,.12f) : ControlPaint.Light(bottom,.16f);
                var ink = button.Enabled ? System.Drawing.Color.FromArgb(52,127,38) : SystemColors.GrayText;
                PetroXLabeledField.PaintVoucherPart(graphics, bounds, top, bottom, false);

                const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                    TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.RightToLeft;
                int gap = Math.Max(2, button.DeviceDpi / 24);
                int textWidth = TextRenderer.MeasureText(graphics, button.Text, button.Font, Size.Empty, flags).Width;
                int icon = Math.Max(0, Math.Min(button.Font.Height, Math.Min(bounds.Height - 4, bounds.Width - textWidth - 3 * gap)));
                int spacing = icon > 0 ? gap : 0;
                int x = Math.Max(0, (bounds.Width - icon - spacing - textWidth) / 2);
                if (icon > 0)
                    PL.PetroXIcons.Draw(graphics, new Rectangle(x, (bounds.Height - icon) / 2, icon, icon), ink, "add");
                x += icon + spacing;
                TextRenderer.DrawText(graphics, button.Text, button.Font, new Rectangle(x, 0, Math.Min(textWidth, bounds.Width - x), bounds.Height), ink, flags);
                if (button.Focused) ControlPaint.DrawFocusRectangle(graphics, Rectangle.Inflate(bounds,-3,-3));
            }
            finally { graphics.Restore(state); }
        }
    }
}
