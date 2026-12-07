using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    // Menu pages have one measured editor above a grid which owns all remaining
    // space. The editor keeps its useful width when the tab grows horizontally.
    internal sealed class PetroXMenuLayout : Panel
    {
        private readonly Form owner;
        private readonly TableLayoutPanel header;
        private readonly Control body;
        private readonly Label heading;
        private readonly Panel headingBox;
        private readonly int editorWidth;
        private readonly frm_accounts.AccountActionRows accountActions;
        private readonly bool contentActionsOnly;
        private bool arranging;

        private PetroXMenuLayout(Form owner, TableLayoutPanel original, Control data, int width, bool modern)
        {
            this.owner = owner;
            Name = "menuPageLayout";
            Tag = "PetroX.MenuLayout";
            Dock = DockStyle.Fill;
            Margin = Padding.Empty;
            Padding = Padding.Empty;
            AutoScroll = false;
            BackColor = owner.BackColor;
            DoubleBuffered = true;
            header = original;
            body = data;
            editorWidth = width;
            accountActions = Descendants(original).OfType<frm_accounts.AccountActionRows>().FirstOrDefault();
            contentActionsOnly = owner.GetType().FullName == "Station_System.PL.frm_getContent";
            heading = Descendants(original).OfType<Label>().FirstOrDefault(label => label.Text == owner.Text);
            if (modern && heading != null && heading.Parent is TableLayoutPanel headingTable)
            {
                var cell = headingTable.GetCellPosition(heading);
                int columnSpan = headingTable.GetColumnSpan(heading), rowSpan = headingTable.GetRowSpan(heading);
                headingTable.Controls.Remove(heading);
                headingBox = new DevComponents.DotNetBar.PanelEx { Name = "menuHeadingBox", Dock = DockStyle.Top, Margin = Padding.Empty, Height = heading.Font.Height + 8 };
                // Paint using the original heading font and insets over the common title surface.
                headingBox.Paint += delegate(object sender, PaintEventArgs e)
                {
                    var inset = heading.Padding;
                    var bounds = Rectangle.FromLTRB(inset.Left, inset.Top,
                        headingBox.ClientSize.Width - inset.Right, headingBox.ClientSize.Height - inset.Bottom);
                    TextRenderer.DrawText(e.Graphics, heading.Text, heading.Font, bounds, heading.ForeColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.RightToLeft);
                };
                heading.Visible = false;
                headingBox.AccessibleName = heading.Text;
                headingBox.Controls.Add(heading);
                headingTable.Controls.Add(headingBox, cell.Column, cell.Row);
                headingTable.SetColumnSpan(headingBox, columnSpan);
                headingTable.SetRowSpan(headingBox, rowSpan);
            }
            owner.SuspendLayout();
            try
            {
                if (body != null) original.Controls.Remove(body);
                owner.Controls.Remove(original);
                header.Name = "menuPageHeader";
                header.Tag = "PetroX.MenuHeader";
                header.Dock = DockStyle.None;
                header.Anchor = AnchorStyles.Top;
                header.Margin = Padding.Empty;
                header.Padding = new Padding(4);
                header.MinimumSize = Size.Empty;
                header.AutoSize = false;
                if (modern) PrepareHeader(header, owner.Text, PetroXDisplay.DesignScaleFactor(owner));
                else PrepareLegacyLabelGroups(header);
                Controls.Add(header);
                if (body != null)
                {
                    body.Dock = DockStyle.None;
                    body.Anchor = AnchorStyles.None;
                    body.Margin = Padding.Empty;
                    body.MinimumSize = Size.Empty;
                    Controls.Add(body);
                }
                owner.MinimumSize = Size.Empty;
                owner.AutoScroll = false;
                owner.Controls.Add(this);
            }
            finally { owner.ResumeLayout(true); }
            foreach (Label label in Descendants(header).OfType<Label>().Where(l => l != heading))
                label.TextChanged += delegate { if (!IsDisposed && !arranging) PerformLayout(); };
        }

        internal static void Install(Form owner, TableLayoutPanel original, Control grid, int width)
        {
            new PetroXMenuLayout(owner, original, grid, width, true).PerformLayout();
        }

        internal static void InstallLegacy(Form owner, TableLayoutPanel original, Control grid, int width)
        {
            new PetroXMenuLayout(owner, original, grid, width, false).PerformLayout();
        }

        internal static void InstallKnownPage(Control root)
        {
            Form owner = root as Form;
            if (owner == null || Descendants(owner).Any(child => child is PetroXMenuLayout)) return;
            string name = owner.GetType().FullName;
            if (name == "Station_System.PL.frm_getContent") { InstallContentPage(owner); return; }
            if (name != "Station_System.PL.frm_ProfessorNoteBook" && name != "dataAcess.forms.frmAccounts") return;
            TableLayoutPanel table = Descendants(owner).OfType<TableLayoutPanel>().FirstOrDefault(child => child.Name == "tableLayoutPanel1");
            DataGridView grid = Descendants(owner).OfType<DataGridView>().FirstOrDefault();
            if (table == null || grid == null || grid.Parent != table) return;
            if (name == "Station_System.PL.frm_ProfessorNoteBook")
                foreach (Control tabs in Descendants(owner).Where(control => control.GetType().Name == "SuperTabControl"))
                {
                    tabs.Dock = DockStyle.Top;
                    tabs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    tabs.MinimumSize = Size.Empty;
                }
            if (name != "dataAcess.forms.frmAccounts")
            {
                table.SuspendLayout();
                table.Controls.Remove(grid);
                table.ColumnCount = 1;
                table.ColumnStyles.Clear();
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                foreach (Control child in table.Controls)
                {
                    table.SetColumn(child, 0);
                    table.SetColumnSpan(child, 1);
                    if (child is GroupBox || child is TableLayoutPanel) child.Dock = DockStyle.Top;
                }
                table.ResumeLayout(true);
            }
            else
            {
                TreeView tree = Descendants(table).OfType<TreeView>().FirstOrDefault();
                if (tree != null) { tree.MinimumSize = new Size(0, 150); tree.Height = 150; }
            }
            int width = name == "dataAcess.forms.frmAccounts" ? 1120 : name == "Station_System.PL.frm_ProfessorNoteBook" ? 960 : 700;
            InstallLegacy(owner, table, grid, width);
        }

        private static void InstallContentPage(Form owner)
        {
            var tables = Descendants(owner).OfType<TableLayoutPanel>().ToArray();
            TableLayoutPanel root = tables.FirstOrDefault(table => table.Name == "tableLayoutPanel2");
            DataGridView[] grids = Descendants(owner).OfType<DataGridView>().ToArray();
            if (root == null || grids.Length != 2) return;
            var body = new TableLayoutPanel { Name = "menuGridArea", Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = 2, RowCount = 1 };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.66667f));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333f));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            foreach (DataGridView grid in grids)
            {
                var oldParent = grid.Parent as TableLayoutPanel;
                if (oldParent != null)
                {
                    oldParent.Controls.Remove(grid);
                    oldParent.ColumnCount = 1; oldParent.ColumnStyles.Clear();
                    oldParent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                    oldParent.RowCount = 1; oldParent.RowStyles.Clear(); oldParent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    foreach (Control actions in oldParent.Controls.Cast<Control>().ToArray())
                    {
                        oldParent.SetCellPosition(actions, new TableLayoutPanelCellPosition(0, 0));
                        var actionTable = actions as TableLayoutPanel;
                        if (actionTable == null) continue;
                        Control[] buttons = actionTable.Controls.Cast<Control>().OrderBy(control => actionTable.GetColumn(control)).ToArray();
                        var flow = new MenuActionFlowPanel { Name = actionTable.Name + "Actions", Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = Padding.Empty };
                        actionTable.Controls.Clear(); actionTable.ColumnCount = 1; actionTable.ColumnStyles.Clear();
                        actionTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                        actionTable.RowCount = 1; actionTable.RowStyles.Clear(); actionTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                        foreach (Control button in buttons) { button.Dock = DockStyle.None; button.Anchor = AnchorStyles.Top; flow.Controls.Add(button); }
                        actionTable.Controls.Add(flow, 0, 0);
                    }
                }
                grid.Dock = DockStyle.Fill; grid.Margin = Padding.Empty;
                body.Controls.Add(grid, grid.Name == "dgv_users" ? 0 : 1, 0);
            }
            // Once the grids have moved out, their old fill containers must
            // measure only the action rows. Keeping their designer heights
            // reserves a mostly empty editor and starves the lower data area.
            foreach (TableLayoutPanel table in tables.Reverse())
            {
                if (table == root) continue;
                table.Tag = "PetroX.MenuFields";
                table.MinimumSize = Size.Empty;
                table.Margin = Padding.Empty;
                table.Dock = DockStyle.Top;
                table.AutoSize = true;
                table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                foreach (RowStyle row in table.RowStyles) { row.SizeType = SizeType.AutoSize; row.Height = 0; }
            }
            Control title = Descendants(root).FirstOrDefault(control => control.Name == "panelEx3");
            if (title != null)
            {
                title.Dock = DockStyle.Top; title.Margin = Padding.Empty; title.Height = title.Font.Height + 10;
                var titleTable = title.Parent as TableLayoutPanel;
                if (titleTable != null) titleTable.SetColumnSpan(title, titleTable.ColumnCount);
            }
            root.ColumnCount = 1; root.ColumnStyles.Clear(); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            InstallLegacy(owner, root, body, 1120);
        }

        internal sealed class MenuActionFlowPanel : FlowLayoutPanel
        {
            public override Size GetPreferredSize(Size proposedSize)
            {
                // Nested auto-size tables can ask for an unconstrained size.
                // Measure wrapping against the row's current useful width.
                if (proposedSize.Width <= 0) proposedSize.Width = Math.Max(1, ClientSize.Width);
                Size preferred = base.GetPreferredSize(proposedSize);
                int used = Controls.Cast<Control>().Where(child => child.Visible)
                    .Select(child => child.Bottom + child.Margin.Bottom).DefaultIfEmpty(0).Max();
                return new Size(preferred.Width, Math.Max(preferred.Height, used + Padding.Bottom));
            }
        }

        internal static void Refresh(Control root)
        {
            if (root == null || root.IsDisposed || root is RecordFormLayout) return;
            if (root is PetroXMenuLayout layout) layout.Arrange();
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) Refresh(child);
        }

        private static void PrepareLegacyLabelGroups(Control root)
        {
            foreach (GroupBox group in Descendants(root).OfType<GroupBox>().ToArray())
            {
                Label[] captions = group.Controls.OfType<Label>().OrderBy(label => label.Top).ToArray();
                if (captions.Length == 0 || captions.Length != group.Controls.Count) continue;
                var rows = new TableLayoutPanel
                {
                    Name = group.Name + "CaptionRows", Dock = DockStyle.Top,
                    AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    ColumnCount = 1, RowCount = captions.Length,
                    Margin = Padding.Empty, Padding = Padding.Empty
                };
                rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                foreach (Label caption in captions)
                {
                    rows.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    caption.Dock = DockStyle.Top;
                    caption.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    caption.TextAlign = ContentAlignment.MiddleRight;
                    rows.Controls.Add(caption, 0, rows.Controls.Count);
                }
                group.AutoSize = true;
                group.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                group.Controls.Add(rows);
            }
        }

        private static void PrepareHeader(Control parent, string title, float scale)
        {
            if (parent is frm_BasicSystemSettings.AccountFieldColumns) return;
            if (parent is TableLayoutPanel table)
            {
                if (table.Name != "menuPageHeader")
                {
                    table.Tag = "PetroX.MenuFields";
                    if (table.Dock == DockStyle.Fill && !Descendants(table).OfType<DataGridView>().Any()) table.Dock = DockStyle.Top;
                }
                table.Margin = new Padding(0, (int)Math.Round(scale), 0, (int)Math.Round(scale));
                foreach (RowStyle row in table.RowStyles) { row.SizeType = SizeType.AutoSize; row.Height = 0; }
                if (table.Parent != null) { table.AutoSize = true; table.AutoSizeMode = AutoSizeMode.GrowAndShrink; }
            }
            if (parent is FlowLayoutPanel actions)
            {
                actions.AutoSize = true;
                actions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                actions.WrapContents = true;
                actions.Dock = DockStyle.Top;
                actions.Margin = new Padding(0, (int)Math.Round(2 * scale), 0, (int)Math.Round(2 * scale));
                actions.Padding = Padding.Empty;
            }
            if (parent is GroupBox group)
            {
                group.AutoSize = true;
                group.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                group.Dock = DockStyle.Top;
                group.MinimumSize = Size.Empty;
                group.Padding = new Padding((int)Math.Round(5 * scale), group.Font.Height + (int)Math.Round(4 * scale), (int)Math.Round(5 * scale), (int)Math.Round(4 * scale));
            }
            if (parent is Label label)
            {
                label.AutoSize = true;
                label.Dock = DockStyle.Top;
                label.Margin = new Padding((int)Math.Round(4 * scale), (int)Math.Round(scale), (int)Math.Round(4 * scale), (int)Math.Round(scale));
                label.Padding = new Padding(0, (int)Math.Round(2 * scale), 0, (int)Math.Round(2 * scale));
                if (label.Text == title)
                {
                    label.Name = "lblHeading";
                    label.TextAlign = ContentAlignment.MiddleCenter;
                    label.BorderStyle = BorderStyle.FixedSingle;
                    label.BackColor = Color.FromArgb(233, 246, 241);
                    label.Margin = new Padding(0, 0, 0, (int)Math.Round(3 * scale));
                }
            }
            if (parent is TextBox text && !text.Multiline || parent is ComboBox || parent is NumericUpDown || parent is DateTimePicker)
            {
                parent.MinimumSize = Size.Empty;
                parent.Dock = DockStyle.Top;
                parent.Margin = new Padding((int)Math.Round(4 * scale), (int)Math.Round(scale), (int)Math.Round(4 * scale), (int)Math.Round(scale));
                if (parent is NumericUpDown number) number.AutoSize = true;
                parent.Height = parent.GetPreferredSize(Size.Empty).Height;
            }
            if (parent is ButtonBase button && !(parent is CheckBox) && !(parent is RadioButton))
            {
                button.Margin = new Padding((int)Math.Round(3 * scale), (int)Math.Round(scale), (int)Math.Round(3 * scale), (int)Math.Round(scale));
                button.MinimumSize = Size.Empty;
                button.Height = Math.Max((int)Math.Round(24 * scale), button.Font.Height + (int)Math.Round(10 * scale));
                if (button.Dock == DockStyle.Fill) button.Dock = DockStyle.Top;
            }
            if (parent is ListBox list)
            {
                list.Height = 88;
                list.MinimumSize = new Size(0, 88);
            }
            foreach (Control child in parent.Controls.Cast<Control>().ToArray()) PrepareHeader(child, title, scale);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            Arrange();
        }

        private void Arrange()
        {
            // The original containers stay alive for form events after their editors and grid move to the record page.
            if (arranging || header == null || IsDisposed || ClientSize.Width <= 0 || RecordFormLayout.IsInstalled(owner)) return;
            arranging = true;
            try
            {
                float scale = PetroXDisplay.DesignScaleFactor(owner);
                int width = Math.Min(ClientSize.Width, (int)Math.Round(editorWidth * scale));
                if (accountActions != null && accountActions.Controls.Count > 0)
                {
                    int required = 4 * accountActions.Controls.Cast<Control>().Select(b => Math.Max(b.MinimumSize.Width, b.GetPreferredSize(Size.Empty).Width) + b.Margin.Horizontal + 2).Max() + 12;
                    width = Math.Min(ClientSize.Width, Math.Max(width, required + (int)(260 * scale)));
                    float percent = Math.Min(94f, Math.Max(52f, required * 100f / Math.Max(1, width)));
                    header.ColumnStyles[0].Width = percent;
                    header.ColumnStyles[1].Width = 100f - percent;
                }
                header.Width = Math.Max(1, width);
                ConstrainCaptions(header);
                PrepareMeasurement(header);
                if (heading != null)
                {
                    heading.AutoSize = false;
                    heading.MinimumSize = headingBox == null ? new Size(0, heading.Font.Height + heading.Padding.Vertical + 8) : Size.Empty;
                    heading.MaximumSize = Size.Empty;
                    if (headingBox == null) { heading.Height = heading.MinimumSize.Height; heading.BorderStyle = BorderStyle.FixedSingle; }
                    else
                    {
                        headingBox.MinimumSize = new Size(0, heading.Font.Height + heading.Padding.Vertical + 8);
                        headingBox.Height = headingBox.MinimumSize.Height;
                        headingBox.Padding = Padding.Empty;
                        heading.Dock = DockStyle.None;
                        heading.Size = Size.Empty;
                        heading.Margin = Padding.Empty;
                        heading.BorderStyle = BorderStyle.None;
                    }
                }
                int height = 1;
                for (int pass = 0; pass < 2; pass++)
                {
                    header.PerformLayout();
                    ConstrainCaptions(header);
                    PrepareMeasurement(header);
                    if (contentActionsOnly) MeasureContentActions();
                    height = header.GetPreferredSize(new Size(width, 0)).Height;
                    header.SetBounds((ClientSize.Width - width) / 2, 0, width, Math.Max(1, height));
                    header.PerformLayout();
                    if (header.GetPreferredSize(new Size(width, 0)).Height == height) break;
                }
                if (body != null) body.SetBounds(0, Math.Min(height, ClientSize.Height), ClientSize.Width, Math.Max(0, ClientSize.Height - height));
            }
            finally { arranging = false; }
        }

        private void MeasureContentActions()
        {
            // Grid-free action tables can retain a height measured when their
            // rows had no useful width. Size these original containers from the
            // wrapping actions at their current width, working from inside out.
            foreach (TableLayoutPanel table in Descendants(header).OfType<TableLayoutPanel>().Reverse().Concat(new[] { header }))
            {
                var heights = new int[Math.Max(1, table.RowCount)];
                foreach (Control child in table.Controls)
                {
                    int row = table.GetRow(child);
                    if (row < 0 || row >= heights.Length || !child.Visible && header.Visible) continue;
                    int height = child.Height;
                    if (child is FlowLayoutPanel flow)
                    {
                        int width = Math.Max(1, table.ClientSize.Width - table.Padding.Horizontal - flow.Margin.Horizontal);
                        height = flow.GetPreferredSize(new Size(width, 0)).Height;
                        flow.Height = height;
                    }
                    heights[row] = Math.Max(heights[row], height + child.Margin.Vertical);
                }
                while (table.RowStyles.Count < heights.Length) table.RowStyles.Add(new RowStyle());
                for (int row = 0; row < table.RowStyles.Count; row++)
                {
                    table.RowStyles[row].SizeType = SizeType.Absolute;
                    table.RowStyles[row].Height = row < heights.Length ? heights[row] : 0;
                }
                table.AutoSize = false;
                table.Height = heights.Sum() + table.Padding.Vertical;
            }
        }

        private static System.Collections.Generic.IEnumerable<Control> Descendants(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;
                foreach (Control nested in Descendants(child)) yield return nested;
            }
        }

        private static void PrepareMeasurement(Control root)
        {
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) PrepareMeasurement(child);
            if (root is frm_accounts.AccountActionRows accountActions) { accountActions.FitRows(); return; }
            if (root is MenuActionFlowPanel actions)
            {
                actions.PerformLayout();
                int bottom = actions.Controls.Cast<Control>().Where(c => c.Visible || !actions.Visible)
                    .Select(c => c.Bottom + c.Margin.Bottom).DefaultIfEmpty(0).Max();
                actions.MinimumSize = new Size(0, bottom + actions.Padding.Bottom);
            }
            if (root is TableLayoutPanel table)
            {
                if (string.Equals(table.Tag as string, "PetroX.MenuFields", StringComparison.Ordinal))
                {
                    PetroXLabeledField[] fields = table.Controls.OfType<PetroXLabeledField>().ToArray();
                    int caption = fields.Select(field => field.PreferredLabelWidth).DefaultIfEmpty(0).Max();
                    foreach (PetroXLabeledField field in fields) if (field.LabelWidth != caption) field.LabelWidth = caption;
                    if (fields.Length > 0)
                    {
                        MeasureFieldRows(table);
                        return;
                    }
                }
                bool rowsChanged = false;
                foreach (RowStyle row in table.RowStyles)
                {
                    if (row.SizeType != SizeType.AutoSize) { row.SizeType = SizeType.AutoSize; rowsChanged = true; }
                    if (row.Height != 0) { row.Height = 0; rowsChanged = true; }
                }
                if (rowsChanged) table.PerformLayout();
                // Legacy nested tables use Dock.Top without AutoSize. Their
                // parent measures the current height, so refresh that height
                // from the measured rows before sizing the outer header.
                if (table.Name != "menuPageHeader" && !table.AutoSize)
                {
                    int height = table.GetPreferredSize(new Size(Math.Max(1, table.Width), 0)).Height;
                    if (table.Height != height) table.Height = height;
                }
            }
            if (root is GroupBox group && group.AutoSize)
            {
                int content = group.Controls.Cast<Control>().Select(child => child.GetPreferredSize(new Size(Math.Max(1, group.ClientSize.Width), 0)).Height + child.Margin.Vertical).DefaultIfEmpty(0).Max();
                var minimum = new Size(0, content + group.Font.Height + group.Padding.Vertical + 8);
                if (group.MinimumSize != minimum) group.MinimumSize = minimum;
            }
            else if (root is GroupBox fixedGroup)
            {
                // Auto-sized table rows use preferred content height. A legacy
                // group must use that same measurement rather than its designer
                // height, otherwise it extends beyond the row that contains it.
                int height = fixedGroup.GetPreferredSize(new Size(Math.Max(1, fixedGroup.Width), 0)).Height;
                if (fixedGroup.Height != height) fixedGroup.Height = height;
            }
        }

        private static void MeasureFieldRows(TableLayoutPanel table)
        {
            int[] widths = table.GetColumnWidths();
            var children = table.Controls.Cast<Control>().Where(child => child.Visible || !table.Visible).ToArray();
            int rowCount = Math.Max(1, Math.Max(Math.Max(table.RowCount, table.RowStyles.Count), children.Select(child => table.GetRow(child) + table.GetRowSpan(child)).DefaultIfEmpty(0).Max()));
            while (table.RowStyles.Count < rowCount) table.RowStyles.Add(new RowStyle());
            var heights = new int[rowCount];
            Func<Control, int> required = child =>
            {
                int column = table.GetColumn(child), span = table.GetColumnSpan(child);
                int width = Math.Max(1, widths.Skip(Math.Max(0, column)).Take(span).Sum() - child.Margin.Horizontal);
                return Math.Max(child.MinimumSize.Height, child.GetPreferredSize(new Size(width, 0)).Height) + child.Margin.Vertical;
            };
            foreach (Control child in children.Where(child => table.GetRowSpan(child) == 1))
            {
                int row = table.GetRow(child);
                if (row >= 0 && row < heights.Length) heights[row] = Math.Max(heights[row], required(child));
            }
            foreach (Control child in children.Where(child => table.GetRowSpan(child) > 1))
            {
                int row = table.GetRow(child), span = table.GetRowSpan(child);
                if (row < 0 || row + span > heights.Length) continue;
                int missing = required(child) - heights.Skip(row).Take(span).Sum();
                if (missing > 0) heights[row + span - 1] += missing;
            }
            bool changed = false;
            for (int row = 0; row < table.RowStyles.Count; row++)
            {
                if (table.RowStyles[row].SizeType != SizeType.Absolute) { table.RowStyles[row].SizeType = SizeType.Absolute; changed = true; }
                if (table.RowStyles[row].Height != heights[row]) { table.RowStyles[row].Height = heights[row]; changed = true; }
            }
            table.AutoSize = false;
            int height = heights.Sum() + table.Padding.Vertical + (table.CellBorderStyle == TableLayoutPanelCellBorderStyle.Single ? heights.Length + 1 : 0);
            if (table.Height != height) { table.Height = height; changed = true; }
            if (changed) table.PerformLayout();
        }

        private void ConstrainCaptions(Control root)
        {
            foreach (Control child in root.Controls.Cast<Control>().ToArray())
            {
                if (child is Label label && child != heading && !(label.Parent is PetroXLabeledField))
                {
                    if (!label.AutoSize) label.AutoSize = true;
                    if (!label.MinimumSize.IsEmpty) label.MinimumSize = Size.Empty;
                    int available = Math.Max(1, root.ClientSize.Width - root.Padding.Horizontal - label.Margin.Horizontal);
                    if (root is TableLayoutPanel table)
                    {
                        var cell = table.GetCellPosition(label);
                        int[] columns = table.GetColumnWidths();
                        if (cell.Column >= 0 && cell.Column < columns.Length)
                            available = Math.Max(1, columns.Skip(cell.Column).Take(table.GetColumnSpan(label)).Sum() - label.Margin.Horizontal);
                    }
                    var maximum = new Size(available, 0);
                    if (label.MaximumSize != maximum) label.MaximumSize = maximum;
                }
                ConstrainCaptions(child);
            }
        }
    }
}
