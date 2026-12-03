using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    internal sealed class ScreenNavigationDialog : Form
    {
        private readonly ListBox fields = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true };
        private readonly Button up = new Button { Text = "↑", AccessibleName = "نقل الحقل إلى الأعلى", Dock = DockStyle.Top, Height = 48 };
        private readonly Button down = new Button { Text = "↓", AccessibleName = "نقل الحقل إلى الأسفل", Dock = DockStyle.Top, Height = 48 };
        private readonly Button save = new Button { Text = "حفظ", AutoSize = true, MinimumSize = new Size(90, 36) };
        private readonly Button close = new Button { Text = "إغلاق", DialogResult = DialogResult.Cancel, AutoSize = true, MinimumSize = new Size(90, 36) };
        private readonly Button restore = new Button { Text = "استعادة الترتيب الافتراضي", AutoSize = true, MinimumSize = new Size(160, 36) };
        private readonly Label status = new Label { Dock = DockStyle.Fill, AutoSize = true, Text = "اختر الحقل ثم استخدم السهمين لتغيير ترتيبه. لا تُطبّق التغييرات إلا بعد الحفظ." };
        private readonly NavigationField[] defaults;
        private readonly Action<string[]> persist;
        private bool useDefault, saving;

        internal ScreenNavigationDialog(string title, NavigationField[] defaultOrder, NavigationField[] currentOrder, Action<string[]> persist, bool reset)
        {
            this.persist = persist;
            defaults = defaultOrder;
            Text = "ترتيب التنقل — " + title;
            Name = "screenNavigationDialog";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = MaximizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(650, 550);
            MinimumSize = new Size(520, 420);
            Font = new Font("Tahoma", 10f);
            BackColor = Color.FromArgb(237, 243, 253);
            var heading = new Label { Text = "ترتيب التنقل بين الحقول", Dock = DockStyle.Fill, AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(10, 32, 75), ForeColor = Color.White, Padding = new Padding(8) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 4 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(heading, 0, 0); layout.SetColumnSpan(heading, 2);
            status.Margin = new Padding(0, 12, 0, 12);
            layout.Controls.Add(status, 0, 1); layout.SetColumnSpan(status, 2);
            layout.Controls.Add(fields, 0, 2);
            var arrows = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5, 0, 0, 0) };
            arrows.Controls.Add(down); arrows.Controls.Add(up); down.BringToFront();
            layout.Controls.Add(arrows, 1, 2);
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true, Padding = new Padding(0, 12, 0, 0) };
            actions.Controls.AddRange(new Control[] { save, close, restore });
            layout.Controls.Add(actions, 0, 3); layout.SetColumnSpan(actions, 2);
            Controls.Add(layout);
            CancelButton = close;
            AcceptButton = save;
            fields.DisplayMember = nameof(NavigationField.Caption);
            fields.SelectedIndexChanged += (sender, args) => UpdateArrows();
            up.Click += (sender, args) => MoveSelected(-1);
            down.Click += (sender, args) => MoveSelected(1);
            restore.Click += (sender, args) => Restore();
            save.Click += async (sender, args) => await SaveAsync();
            SetFields(currentOrder);
            if (reset) Restore();
        }

        private void SetFields(IEnumerable<NavigationField> order)
        {
            fields.Items.Clear(); fields.Items.AddRange(order.Cast<object>().ToArray());
            if (fields.Items.Count > 0) fields.SelectedIndex = 0;
            UpdateArrows();
        }

        private void UpdateArrows()
        {
            up.Enabled = !saving && fields.SelectedIndex > 0;
            down.Enabled = !saving && fields.SelectedIndex >= 0 && fields.SelectedIndex < fields.Items.Count - 1;
        }

        private void MoveSelected(int direction)
        {
            int index = fields.SelectedIndex, next = index + direction;
            if (saving || index < 0 || next < 0 || next >= fields.Items.Count) return;
            object field = fields.Items[index]; fields.Items.RemoveAt(index); fields.Items.Insert(next, field); fields.SelectedIndex = next;
            useDefault = false;
        }

        private void Restore()
        {
            SetFields(defaults); useDefault = true;
            status.Text = "تم اختيار الترتيب الافتراضي. اضغط حفظ لتطبيقه، أو إغلاق لتجاهل التغيير.";
        }

        private async Task SaveAsync()
        {
            if (saving) return;
            string[] order = useDefault ? Array.Empty<string>() : fields.Items.Cast<NavigationField>().Select(field => field.Key).ToArray();
            saving = true; fields.Enabled = save.Enabled = close.Enabled = restore.Enabled = false; UpdateArrows(); UseWaitCursor = true;
            try
            {
                await Task.Run(() => persist(order));
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "تعذر حفظ ترتيب التنقل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                saving = false;
                if (!IsDisposed) { fields.Enabled = save.Enabled = close.Enabled = restore.Enabled = true; UpdateArrows(); UseWaitCursor = false; }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs args)
        {
            if (saving && DialogResult != DialogResult.OK) args.Cancel = true;
            base.OnFormClosing(args);
        }
    }
}
