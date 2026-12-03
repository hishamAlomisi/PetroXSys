using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    internal sealed class DisplaySpacingDialog : Form
    {
        private sealed class SpacingEditor
        {
            internal readonly NumericUpDown[] Directions = new NumericUpDown[4];
            internal readonly CheckBox AllDirections;
            internal readonly NumericUpDown AllValue;
            private bool loading;

            internal SpacingEditor(TabPage page, string prefix, int top, int right, int bottom, int left)
            {
                var rows = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6,
                    Padding = new Padding(10), RightToLeft = RightToLeft.Yes };
                rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
                rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
                page.Controls.Add(rows);
                string[] names = { "Top", "Right", "Bottom", "Left" };
                string[] captions = { "أعلى", "يمين", "أسفل", "يسار" };
                int[] values = { top, right, bottom, left };
                for (int index = 0; index < 4; index++)
                {
                    rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
                    rows.Controls.Add(new Label { Text = captions[index], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, index);
                    Directions[index] = Number(prefix + names[index]);
                    Directions[index].Value = values[index];
                    Directions[index].AccessibleName = page.Text + " " + captions[index];
                    rows.Controls.Add(Directions[index], 1, index);
                }
                rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
                AllDirections = new CheckBox { Name = prefix + "AllDirections", Text = "قيمة واحدة لجميع الاتجاهات",
                    Dock = DockStyle.Fill, AutoSize = true, Checked = values.All(value => value == top) };
                AllValue = Number(prefix + "AllValue");
                AllValue.AccessibleName = page.Text + " لجميع الاتجاهات";
                AllValue.Value = top;
                rows.Controls.Add(AllDirections, 0, 4); rows.Controls.Add(AllValue, 1, 4);
                rows.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                var hint = new Label { Text = "القيم من 0 إلى 64؛ تتكيف مع تكبير ويندوز.", Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft };
                rows.Controls.Add(hint, 0, 5); rows.SetColumnSpan(hint, 2);
                AllDirections.CheckedChanged += delegate { UpdateUnified(); };
                AllValue.ValueChanged += delegate { UpdateUnified(); };
                UpdateUnified();
            }

            private static NumericUpDown Number(string name)
            { return new NumericUpDown { Name = name, Minimum = 0, Maximum = 64, Dock = DockStyle.Fill, TextAlign = HorizontalAlignment.Center }; }
            private void UpdateUnified()
            {
                if (loading) return;
                loading = true;
                try
                {
                    AllValue.Enabled = AllDirections.Checked;
                    foreach (var direction in Directions)
                    {
                        direction.Enabled = !AllDirections.Checked;
                        if (AllDirections.Checked) direction.Value = AllValue.Value;
                    }
                }
                finally { loading = false; }
            }
            internal int Top => (int)Directions[0].Value;
            internal int Right => (int)Directions[1].Value;
            internal int Bottom => (int)Directions[2].Value;
            internal int Left => (int)Directions[3].Value;
        }

        private readonly SpacingEditor margin;
        private readonly SpacingEditor padding;
        private readonly CheckBox fillAvailableSpace;
        internal DisplayStyle Result { get; private set; }
        internal bool FillAvailableSpace { get { return fillAvailableSpace != null && fillAvailableSpace.Checked; } }

        internal DisplaySpacingDialog(string caption, DisplayStyle style)
            : this(caption, style, null) { }

        internal DisplaySpacingDialog(string caption, DisplayStyle style, bool? fitButtons)
        {
            Name = "displaySpacingDialog";
            Text = "الهوامش والمسافة الداخلية — " + caption;
            Tag = "PetroX.DisplayPreview";
            Icon = PetroXBrand.Icon;
            Font = new Font("Segoe UI", 9f);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(430, fitButtons.HasValue ? 338 : 300);
            Result = style.Clone();
            var shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8) };
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(shell);
            var tabs = new TabControl { Name = "spacingTabs", Dock = DockStyle.Fill };
            RecordTabStyle.Apply(tabs);
            var marginTab = new TabPage("الهوامش الخارجية (Margin)");
            var paddingTab = new TabPage("المسافة الداخلية (Padding)");
            tabs.TabPages.AddRange(new[] { marginTab, paddingTab });
            shell.Controls.Add(tabs, 0, 0);
            margin = new SpacingEditor(marginTab, "margin", style.MarginTop, style.MarginRight, style.MarginBottom, style.MarginLeft);
            padding = new SpacingEditor(paddingTab, "padding", style.PaddingTop, style.PaddingRight, style.PaddingBottom, style.PaddingLeft);
            if (fitButtons.HasValue)
            {
                fillAvailableSpace = new CheckBox { Name = "buttonFillAvailableSpace", Text = "احتواء المساحة",
                    Dock = DockStyle.Bottom, Height = 34, Checked = fitButtons.Value, Padding = new Padding(10, 0, 10, 0) };
                paddingTab.Controls.Add(fillAvailableSpace);
                fillAvailableSpace.BringToFront();
            }
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
            var apply = new Button { Name = "applySpacing", Text = "اعتماد", AutoSize = true };
            var cancel = new Button { Name = "cancelSpacing", Text = "إلغاء", AutoSize = true, DialogResult = DialogResult.Cancel };
            actions.Controls.AddRange(new Control[] { apply, cancel }); shell.Controls.Add(actions, 0, 1);
            AcceptButton = apply; CancelButton = cancel;
            apply.Click += delegate
            {
                Result.MarginLeft = margin.Left; Result.MarginTop = margin.Top;
                Result.MarginRight = margin.Right; Result.MarginBottom = margin.Bottom;
                Result.PaddingLeft = padding.Left; Result.PaddingTop = padding.Top;
                Result.PaddingRight = padding.Right; Result.PaddingBottom = padding.Bottom;
                DialogResult = DialogResult.OK; Close();
            };
        }
    }
}
