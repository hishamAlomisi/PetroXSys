using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class MessageDialog
    {
        private static readonly Color Navy = Color.FromArgb(8, 32, 76);
        private static readonly Color Paper = Color.FromArgb(238, 244, 255);

        public static DialogResult Show(string text, string caption = "", MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1,
            MessageBoxOptions options = 0) => Show(null, text, caption, buttons, icon, defaultButton, options);

        public static DialogResult Show(IWin32Window owner, string text, string caption = "", MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1,
            MessageBoxOptions options = 0)
        {
            var actions = Actions(buttons);
            int selected = Math.Min(actions.Length - 1, (int)defaultButton / 256);
            DialogResult dismiss = actions.Contains(DialogResult.Cancel) ? DialogResult.Cancel :
                buttons == MessageBoxButtons.OK ? DialogResult.OK : DialogResult.None;
            owner = owner ?? Form.ActiveForm;
            if (owner == null && GetActiveWindow() != IntPtr.Zero) owner = new WindowOwner(GetActiveWindow());
            Rectangle workArea = owner != null ? Screen.FromHandle(owner.Handle).WorkingArea : Screen.FromPoint(Cursor.Position).WorkingArea;
            using (var titleFont = new Font("Tahoma", 11, FontStyle.Bold))
            using (var font = new Font("Tahoma", 10))
            using (var artwork = Artwork(icon))
            using (var dialog = new Dialog(dismiss))
            {
                bool rtl = options.HasFlag(MessageBoxOptions.RtlReading) || HasArabic(text) || HasArabic(caption);
                dialog.Text = caption ?? string.Empty;
                dialog.Tag = "PetroX.DisplayPreview";
                dialog.Font = font;
                dialog.StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
                dialog.BackColor = Paper;
                dialog.FormBorderStyle = FormBorderStyle.None;
                dialog.ShowInTaskbar = false;
                dialog.AutoScaleMode = AutoScaleMode.None;
                dialog.Paint += (s, e) => e.Graphics.DrawRectangle(Pens.SteelBlue, 0, 0, dialog.ClientSize.Width - 1, dialog.ClientSize.Height - 1);
                int buttonWidth = Math.Max(115, actions.Max(action => TextRenderer.MeasureText(LabelFor(action), font).Width + 36));
                int iconWidth = artwork == null ? 0 : 65;
                text = text ?? string.Empty;
                var wordWrap = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;
                int width = Math.Min(Math.Max(360, workArea.Width - 32), Math.Min(670, Math.Max(
                    56 + actions.Length * (buttonWidth + 10), TextRenderer.MeasureText(text, font).Width + iconWidth + 64)));
                int bodyWidth = width - iconWidth - 42;
                int bodyHeight = TextRenderer.MeasureText(text, font, new Size(bodyWidth, int.MaxValue), wordWrap).Height;
                int contentHeight = Math.Max(65, Math.Min(bodyHeight + 10, Math.Max(65, workArea.Height - 165)));
                dialog.ClientSize = new Size(width, 38 + contentHeight + 68);

                var title = new Panel { Bounds = new Rectangle(1, 1, width - 2, 38), BackColor = Navy };
                title.Paint += (s, e) => PaintTitle(e.Graphics, title.ClientRectangle, dialog.Text, titleFont, rtl);
                dialog.Controls.Add(title);
                var body = new Panel { AutoScroll = bodyHeight > contentHeight - 8,
                    Bounds = new Rectangle(rtl ? 19 : 19 + iconWidth, 44, bodyWidth + 6, contentHeight), BackColor = Paper };
                var label = new Label { Text = text, Font = font, ForeColor = Navy, UseMnemonic = false,
                    RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No, AutoSize = false,
                    TextAlign = rtl || options.HasFlag(MessageBoxOptions.RightAlign) ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
                    Bounds = new Rectangle(0, 0, bodyWidth - (body.AutoScroll ? SystemInformation.VerticalScrollBarWidth : 0), Math.Max(bodyHeight + 8, contentHeight)) };
                if (body.AutoScroll)
                {
                    label.Height = TextRenderer.MeasureText(text, font, new Size(label.Width, int.MaxValue), wordWrap).Height + 8;
                    body.AutoScrollMinSize = new Size(0, label.Height);
                }
                body.Controls.Add(label);
                dialog.Controls.Add(body);
                if (artwork != null)
                    dialog.Controls.Add(new PictureBox { Image = artwork, SizeMode = PictureBoxSizeMode.Zoom,
                        Bounds = new Rectangle(rtl ? width - 69 : 20, 54, 48, 48) });

                int start = (width - (buttonWidth + 10) * actions.Length + 10) / 2;
                for (int i = 0; i < actions.Length; i++)
                {
                    DialogResult result = actions[i];
                    var button = CreateButton(result, icon, font);
                    button.Bounds = new Rectangle(start + (rtl ? actions.Length - i - 1 : i) * (buttonWidth + 10),
                        dialog.ClientSize.Height - 51, buttonWidth, 36);
                    button.TabIndex = i;
                    button.Click += (s, e) => dialog.Choose(result);
                    dialog.Controls.Add(button);
                    if (i == selected) { dialog.AcceptButton = button; dialog.ActiveControl = button; }
                    if (result == dismiss) dialog.CancelButton = button;
                }
                return owner == null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
            }
        }

        private static void PaintTitle(Graphics graphics, Rectangle bounds, string text, Font font, bool rtl)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color[] stripeColors = { Color.FromArgb(176, 215, 245), Color.FromArgb(56, 123, 181), Color.FromArgb(200, 229, 249) };
            int[] ends = { 42, 77, 87 };
            for (int i = 2; i >= 0; i--)
                using (var brush = new SolidBrush(stripeColors[i]))
                {
                    int end = ends[i];
                    int bottom = Math.Max(0, end - bounds.Height);
                    graphics.FillPolygon(brush, new[] { new Point(0, 0), new Point(end, 0), new Point(bottom, bounds.Height), new Point(0, bounds.Height) });
                }
            var title = new Rectangle(90, 0, bounds.Width - 105, bounds.Height);
            TextRenderer.DrawText(graphics, text, font, title, Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left));
        }

        private static Button CreateButton(DialogResult result, MessageBoxIcon icon, Font font)
        {
            bool negative = result == DialogResult.No || result == DialogResult.Abort;
            bool errorOk = result == DialogResult.OK && icon == MessageBoxIcon.Error;
            bool warningOk = result == DialogResult.OK && icon == MessageBoxIcon.Warning;
            Color background = negative || errorOk ? Color.FromArgb(255, 210, 216) : warningOk ? Color.FromArgb(255, 225, 180) :
                result == DialogResult.Retry ? Color.FromArgb(201, 239, 227) : Color.FromArgb(213, 230, 255);
            Color accent = negative || errorOk ? Color.FromArgb(134, 23, 42) : warningOk ? Color.FromArgb(111, 65, 5) : Navy;
            var button = new Button { Text = LabelFor(result), AutoSize = false, Font = font,
                UseVisualStyleBackColor = false, FlatStyle = FlatStyle.Flat, BackColor = background, ForeColor = accent,
                UseCompatibleTextRendering = false, AutoEllipsis = false, Padding = new Padding(5,0,5,0), TextAlign = ContentAlignment.MiddleCenter };
            button.FlatAppearance.BorderColor = Color.FromArgb(145, 179, 227);
            Font fitted = null;
            bool fitting = false;
            Action fit = () =>
            {
                if(fitting || button.IsDisposed || button.ClientSize.Width < 12 || button.ClientSize.Height < 12) return;
                fitting = true;
                try
                {
                    using(var graphics=button.CreateGraphics())
                    {
                        Size available=new Size(Math.Max(1,button.ClientSize.Width-button.Padding.Horizontal-8),Math.Max(1,button.ClientSize.Height-button.Padding.Vertical-6));
                        float points=font.SizeInPoints;
                        Font candidate=null;
                        while(points>=6)
                        {
                            candidate=new Font(font.FontFamily,points,font.Style,GraphicsUnit.Point);
                            Size measured=TextRenderer.MeasureText(graphics,button.Text,candidate,new Size(int.MaxValue,int.MaxValue),TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding);
                            if(measured.Width<=available.Width && measured.Height<=available.Height) break;
                            candidate.Dispose();candidate=null;points-=0.25f;
                        }
                        if(candidate!=null)
                        { Font previous=fitted;fitted=candidate;button.Font=fitted;previous?.Dispose(); }
                    }
                }
                finally { fitting=false; }
            };
            button.SizeChanged+=(sender,args)=>fit();
            button.FontChanged+=(sender,args)=>fit();
            button.PaddingChanged+=(sender,args)=>fit();
            button.HandleCreated+=(sender,args)=>fit();
            button.Disposed+=(sender,args)=>fitted?.Dispose();
            return button;
        }

        private static Bitmap Artwork(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Error: return SystemIcons.Error.ToBitmap();
                case MessageBoxIcon.Warning: return SystemIcons.Warning.ToBitmap();
                case MessageBoxIcon.Information: return SystemIcons.Information.ToBitmap();
                case MessageBoxIcon.Question: return SystemIcons.Question.ToBitmap();
                default: return null;
            }
        }

        private static DialogResult[] Actions(MessageBoxButtons buttons)
        {
            switch (buttons)
            {
                case MessageBoxButtons.OKCancel: return new[] { DialogResult.OK, DialogResult.Cancel };
                case MessageBoxButtons.YesNo: return new[] { DialogResult.Yes, DialogResult.No };
                case MessageBoxButtons.YesNoCancel: return new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel };
                case MessageBoxButtons.RetryCancel: return new[] { DialogResult.Retry, DialogResult.Cancel };
                case MessageBoxButtons.AbortRetryIgnore: return new[] { DialogResult.Abort, DialogResult.Retry, DialogResult.Ignore };
                default: return new[] { DialogResult.OK };
            }
        }

        private static string LabelFor(DialogResult action)
        {
            switch (action)
            {
                case DialogResult.Cancel: return "إلغاء";
                case DialogResult.Yes: return "نعم";
                case DialogResult.No: return "لا";
                case DialogResult.Retry: return "إعادة المحاولة";
                case DialogResult.Abort: return "إيقاف";
                case DialogResult.Ignore: return "تجاهل";
                default: return "موافق";
            }
        }

        private static bool HasArabic(string text) => text != null && text.Any(ch => ch >= '\u0600' && ch <= '\u06ff');

        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        private sealed class WindowOwner : IWin32Window
        {
            public IntPtr Handle { get; }
            internal WindowOwner(IntPtr handle) { Handle = handle; }
        }

        private sealed class Dialog : Form
        {
            private readonly DialogResult dismiss;
            internal Dialog(DialogResult dismiss) { this.dismiss = dismiss; }
            internal void Choose(DialogResult choice) { DialogResult = choice; Close(); }

            protected override bool ProcessDialogKey(Keys keyData)
            {
                if (keyData != Keys.Escape) return base.ProcessDialogKey(keyData);
                if (dismiss != DialogResult.None) Choose(dismiss);
                return true;
            }

            protected override void OnFormClosing(FormClosingEventArgs e)
            {
                if (e.CloseReason == CloseReason.UserClosing && DialogResult == DialogResult.Cancel && dismiss != DialogResult.Cancel)
                {
                    e.Cancel = dismiss == DialogResult.None;
                    DialogResult = e.Cancel ? DialogResult.None : dismiss;
                }
                base.OnFormClosing(e);
            }
        }
    }
}
