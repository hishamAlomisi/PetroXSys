using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Wpf = System.Windows.Controls;

namespace dataAcess.Presentation
{
    public static class BranchRecordScreen
    {
        private const string BranchName = "BranchName";
        private const string BranchId = "BranchID";
        private const string BranchHeader = "الفرع";
        private static readonly ConditionalWeakTable<Forms.Form, Screen> screens = new ConditionalWeakTable<Forms.Form, Screen>();

        private sealed class Screen
        {
            internal bool Hosted;
            internal bool IsReport;
            internal Func<string> ReportAction;
            internal string RefreshPermission => ReportAction?.Invoke() ?? (IsReport ? "Refresh" : null);
            internal long[] Branches = Array.Empty<long>();
            internal string ReportBranch = "";
            internal Action Refresh;
            internal readonly HashSet<Forms.DataGridView> NativeGrids = new HashSet<Forms.DataGridView>();
        }

        public static void MarkHosted(Forms.Form screen)
        {
            screens.GetOrCreateValue(screen).Hosted = true;
        }

        public static void ResetTabBranches(Forms.Form screen)
        {
            if (screens.TryGetValue(screen, out var state))
            {
                state.Branches = Array.Empty<long>();
                state.ReportBranch = "";
            }
        }

        internal static string ReportBranch(Forms.Form screen) => clsSettings.IsAdministrationBranch
            ? (screens.TryGetValue(screen, out var state) ? state.ReportBranch : "")
            : (string.IsNullOrWhiteSpace(clsSettings.BranchName) ? "" : " في فرع " + clsSettings.BranchName);

        public static void Configure(Forms.Form screen, Action refresh, params Forms.DataGridView[] grids)
        {
            var state = screens.GetOrCreateValue(screen);
            state.Refresh = refresh;
            foreach (Forms.DataGridView grid in grids)
            {
                state.NativeGrids.Add(grid);
                WatchNativeGrid(screen, grid, true);
            }
        }

        public static void Configure(Forms.Form screen, Action refresh, Wpf.DataGrid grid, string branchProperty = null)
        {
            screens.GetOrCreateValue(screen).Refresh = refresh;
            WatchWpfGrid(screen, grid, true, branchProperty);
        }

        public static void SetReportAction(Forms.Form screen, Func<string> action)
        {
            screens.GetOrCreateValue(screen).ReportAction = action ?? throw new ArgumentNullException(nameof(action));
        }

        private static void MakeReportGridReadOnly(Forms.DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            foreach (Forms.DataGridViewColumn column in grid.Columns) column.ReadOnly = true;
            grid.ColumnAdded += (sender, args) => args.Column.ReadOnly = true;
        }

        private static void MakeReportGridReadOnly(Wpf.DataGrid grid)
        {
            grid.IsReadOnly = true;
            grid.CanUserAddRows = false;
            grid.CanUserDeleteRows = false;
            foreach (Wpf.DataGridColumn column in grid.Columns) column.IsReadOnly = true;
            grid.AutoGeneratingColumn += (sender, args) => args.Column.IsReadOnly = true;
            grid.Columns.CollectionChanged += (sender, args) =>
            {
                foreach (Wpf.DataGridColumn column in grid.Columns) column.IsReadOnly = true;
            };
        }

        public static void ConfigureReport(Forms.Form screen, Action refresh, params Forms.DataGridView[] grids)
        {
            var state = screens.GetOrCreateValue(screen);
            state.Refresh = refresh;
            state.IsReport = true;
            foreach (Forms.DataGridView grid in grids)
            {
                MakeReportGridReadOnly(grid);
                state.NativeGrids.Add(grid);
                WatchNativeGrid(screen, grid, false);
            }
            AccountDirectoryUpdates.WatchResults(screen, names =>
            {
                if (BranchPermissions.Allows(screen.GetType().Name, state.RefreshPermission) &&
                    (grids.Any(grid => grid.DataSource != null) || (screen as BaseForm)?.IsLoadingReport == true))
                {
                    (screen as BaseForm)?.CancelReport();
                    refresh();
                }
            });
        }

        public static void ConfigureReport(Forms.Form screen, Action refresh, params Wpf.DataGrid[] grids)
        {
            var state = screens.GetOrCreateValue(screen);
            state.Refresh = refresh;
            state.IsReport = true;
            foreach (Wpf.DataGrid grid in grids)
            {
                MakeReportGridReadOnly(grid);
                WatchWpfGrid(screen, grid, false, null);
            }
            AccountDirectoryUpdates.WatchResults(screen, names =>
            {
                if (BranchPermissions.Allows(screen.GetType().Name, state.RefreshPermission) &&
                    (grids.Any(grid => grid.ItemsSource != null) || (screen as BaseForm)?.IsLoadingReport == true))
                {
                    (screen as BaseForm)?.CancelReport();
                    refresh();
                }
            });
        }

        public static bool IsRecordGrid(Forms.Form screen, Forms.DataGridView grid)
        {
            return screen != null && screens.TryGetValue(screen, out Screen state) && state.NativeGrids.Contains(grid);
        }

        public static Action SelectorFor(Forms.Form screen)
        {
            if (!clsSettings.IsAdministrationBranch || !BranchDatabase.IsInstalled ||
                !screens.TryGetValue(screen, out Screen state) || !state.Hosted || state.Refresh == null)
                return null;
            return () => SelectBranches(screen, state);
        }

        public static void AttachHeading(Forms.Form screen, RecordHeading heading)
        {
            heading.SetBranchSelector(SelectorFor(screen));
        }

        public static IDisposable Use(Forms.Form screen, bool includeBranchColumns = false, bool includeReferenceRecords = false)
        {
            // A modal child can inherit the scope of the action that opened it.
            Screen state = null;
            if (screen != null) screens.TryGetValue(screen, out state);
            bool hosted = state?.Hosted == true;
            IReadOnlyCollection<long> branches = hosted ? state.Branches : BranchDataScope.OperationBranches;
            bool report = state?.IsReport == true || (!hosted && BranchDataScope.IsOperationReport);
            return BranchDataScope.UseOperationBranches(branches, includeBranchColumns && hosted && !report, includeReferenceRecords,
                operationReport: report);
        }

        private static void SelectBranches(Forms.Form owner, Screen state)
        {
            // Do not relabel an existing report unless the operator can run it again.
            if (state.RefreshPermission is string action && !BranchPermissions.Check(owner, action)) return;
            try
            {
                using DataTable branches = Requests.getData(
                    "SELECT ID, BranchNameArabic FROM dbo.tblBranches" +
                    " ORDER BY BranchNameArabic, ID");
                if (!branches.Columns.Contains("ID") || !branches.Columns.Contains("BranchNameArabic"))
                {
                    string message = branches.Rows.Count > 0 ? Convert.ToString(branches.Rows[0][0]) : "تعذر تحميل الفروع.";
                    throw new InvalidOperationException(message);
                }

                using var selector = new BranchSelector(branches, state.Branches);
                if (selector.ShowDialog(owner.TopLevelControl ?? owner) != Forms.DialogResult.OK) return;
                var selected = selector.SelectedBranches;
                var names = branches.AsEnumerable().Where(row => selected.Contains(Convert.ToInt64(row["ID"])))
                    .Select(row => Convert.ToString(row["BranchNameArabic"])).ToArray();
                state.ReportBranch = names.Length == 0 || names.Length == branches.Rows.Count ? "" :
                    (names.Length == 1 ? " في فرع " : " في فروع ") + string.Join("، ", names);
                ApplySelection(state, selected);
            }
            catch (Exception exception)
            {
                Forms.MessageBox.Show(owner, exception.Message, "اختيار الفروع", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error,
                    Forms.MessageBoxDefaultButton.Button1, Forms.MessageBoxOptions.RtlReading | Forms.MessageBoxOptions.RightAlign);
            }
        }

        private static void ApplySelection(Screen state, long[] selected)
        {
            if (state.Branches.SequenceEqual(selected)) return;
            state.Branches = selected;
            state.Refresh();
        }

        public static bool IsMetadataColumn(string name) => IsBranchId(name) || IsBranchName(name) || name == BranchHeader;

        private static bool IsBranchId(string name) => string.Equals(name, BranchId, StringComparison.OrdinalIgnoreCase);

        private static bool IsBranchName(string name) => string.Equals(name, BranchName, StringComparison.OrdinalIgnoreCase);

        private static string Field(Forms.DataGridViewColumn column) =>
            string.IsNullOrEmpty(column.DataPropertyName) ? column.Name : column.DataPropertyName;

        private static void WatchNativeGrid(Forms.Form owner, Forms.DataGridView grid, bool showBranch)
        {
            bool applying = false;
            void Apply()
            {
                if (applying || grid.IsDisposed) return;
                applying = true;
                try
                {
                    var columns = grid.Columns.Cast<Forms.DataGridViewColumn>().ToArray();
                    foreach (Forms.DataGridViewColumn metadata in columns.Where(column => IsBranchId(Field(column)) ||
                        (BranchDatabase.IsInstalled && Field(column) == BranchHeader)))
                        metadata.Visible = false;
                    Forms.DataGridViewColumn[] names = columns.Where(column => IsBranchName(Field(column))).ToArray();
                    if (!showBranch || !clsSettings.IsAdministrationBranch || !BranchDatabase.IsInstalled ||
                        !screens.TryGetValue(owner, out Screen screen) || !screen.Hosted)
                    {
                        foreach (Forms.DataGridViewColumn column in names) column.Visible = false;
                        return;
                    }

                    PropertyDescriptor field = grid.DataSource == null ? null :
                        Forms.ListBindingHelper.GetListItemProperties(grid.DataSource, grid.DataMember, null).Find(BranchName, true);
                    Forms.DataGridViewColumn branch = names.FirstOrDefault();
                    if (branch == null && field != null)
                    {
                        branch = new Forms.DataGridViewTextBoxColumn
                        {
                            Name = BranchName,
                            DataPropertyName = field.Name,
                            ReadOnly = true,
                            MinimumWidth = 74,
                            Width = 115
                        };
                        grid.Columns.Add(branch);
                    }
                    if (branch != null)
                    {
                        branch.HeaderText = BranchHeader;
                        branch.Visible = field != null;
                        branch.DisplayIndex = grid.Columns.Count - 1;
                    }
                    foreach (Forms.DataGridViewColumn duplicate in names.Skip(1)) duplicate.Visible = false;
                }
                finally { applying = false; }
            }

            grid.DataBindingComplete += (sender, args) => Apply();
            grid.DataSourceChanged += (sender, args) => Apply();
            owner.Load += (sender, args) => Apply();
        }

        private static void WatchWpfGrid(Forms.Form owner, Wpf.DataGrid grid, bool showBranch, string branchProperty)
        {
            if (showBranch) AccountDirectoryUpdates.WatchResults(owner, names =>
                AccountDirectoryUpdates.RefreshNames((grid.ItemsSource as DataView)?.Table, names));
            Wpf.DataGridTextColumn branchColumn = null;
            Wpf.DataGridColumn suppressedBranchColumn = null;
            bool queued = false;
            void Apply()
            {
                queued = false;
                if (owner.IsDisposed) return;
                bool visible = showBranch && clsSettings.IsAdministrationBranch && BranchDatabase.IsInstalled &&
                    screens.TryGetValue(owner, out Screen screen) && screen.Hosted;
                foreach (Wpf.DataGridBoundColumn column in grid.Columns.OfType<Wpf.DataGridBoundColumn>().ToArray())
                {
                    if (!(column.Binding is Binding binding)) continue;
                    string path = binding.Path?.Path?.Trim('[', ']');
                    if (IsBranchId(path)) column.Visibility = Visibility.Collapsed;
                    if (column != branchColumn && IsBranchName(path))
                    {
                        column.Visibility = Visibility.Collapsed;
                        suppressedBranchColumn = column;
                    }
                }

                var fields = (grid.ItemsSource as ITypedList)?.GetItemProperties(null);
                string field = fields?.Find(BranchName, true)?.Name;
                string pathForName = branchProperty ?? (field == null ? null : "[" + field + "]");
                if (!visible || pathForName == null)
                {
                    if (branchColumn != null) branchColumn.Visibility = Visibility.Collapsed;
                    return;
                }

                if (branchColumn == null || !grid.Columns.Contains(branchColumn))
                {
                    branchColumn = new Wpf.DataGridTextColumn
                    {
                        Header = BranchHeader,
                        Binding = new Binding(pathForName) { Mode = BindingMode.OneWay },
                        Width = new Wpf.DataGridLength(1, Wpf.DataGridLengthUnitType.Star),
                        MinWidth = 75,
                        ElementStyle = (Style)grid.TryFindResource("CellText") ??
                            (suppressedBranchColumn as Wpf.DataGridTextColumn)?.ElementStyle
                    };
                    grid.Columns.Add(branchColumn);
                }
                else branchColumn.Visibility = Visibility.Visible;
            }

            void Schedule()
            {
                if (queued || owner.IsDisposed || grid.Dispatcher.HasShutdownStarted) return;
                queued = true;
                grid.Dispatcher.BeginInvoke(DispatcherPriority.DataBind, new Action(Apply));
            }

            var source = DependencyPropertyDescriptor.FromProperty(Wpf.ItemsControl.ItemsSourceProperty, typeof(Wpf.DataGrid));
            EventHandler onSourceChanged = (sender, args) => Schedule();
            source.AddValueChanged(grid, onSourceChanged);
            grid.Loaded += (sender, args) => Schedule();
            grid.Columns.CollectionChanged += (sender, args) =>
            {
                if (branchColumn == null || !grid.Columns.Contains(branchColumn)) Schedule();
            };
            owner.Disposed += (sender, args) => source.RemoveValueChanged(grid, onSourceChanged);
            Schedule();
        }

        private sealed class BranchSelector : Forms.Form
        {
            private readonly Forms.CheckedListBox choices;
            private readonly long[] ids;
            private bool updating;

            internal BranchSelector(DataTable directory, IReadOnlyCollection<long> selected)
            {
                Text = "اختيار الفروع";
                StartPosition = Forms.FormStartPosition.CenterParent;
                FormBorderStyle = Forms.FormBorderStyle.FixedDialog;
                ShowInTaskbar = false;
                MaximizeBox = MinimizeBox = false;
                RightToLeft = Forms.RightToLeft.Yes;
                RightToLeftLayout = true;
                AutoScaleMode = Forms.AutoScaleMode.Font;
                Font = new Font(System.Drawing.SystemFonts.MessageBoxFont.FontFamily, 10);
                ClientSize = new System.Drawing.Size(300, 308);
                Padding = new Forms.Padding(12);

                choices = new Forms.CheckedListBox
                {
                    Dock = Forms.DockStyle.Fill,
                    CheckOnClick = true,
                    IntegralHeight = false,
                    AccessibleName = "الفروع"
                };

                ids = directory.AsEnumerable().Select(row => Convert.ToInt64(row["ID"])).ToArray();
                choices.Items.Add("<كافة الفروع>");
                foreach (DataRow branch in directory.Rows) choices.Items.Add(Convert.ToString(branch["BranchNameArabic"]));
                for (int index = 0; index < ids.Length; index++)
                    choices.SetItemChecked(index + 1, selected.Contains(ids[index]));
                choices.SetItemChecked(0, choices.CheckedItems.Count == 0);
                choices.ItemCheck += ChangeCheck;

                var buttons = new Forms.FlowLayoutPanel
                {
                    Dock = Forms.DockStyle.Bottom,
                    FlowDirection = Forms.FlowDirection.LeftToRight,
                    Padding = new Forms.Padding(0, 8, 0, 0),
                    AutoSize = true
                };
                var accept = new Forms.Button { Text = "موافق", AutoSize = true, DialogResult = Forms.DialogResult.OK };
                var cancel = new Forms.Button { Text = "إلغاء", AutoSize = true, DialogResult = Forms.DialogResult.Cancel };
                buttons.Controls.Add(accept);
                buttons.Controls.Add(cancel);
                AcceptButton = accept;
                CancelButton = cancel;
                Controls.Add(choices);
                Controls.Add(buttons);
            }

            internal long[] SelectedBranches => Enumerable.Range(0, ids.Length)
                .Where(index => choices.GetItemChecked(index + 1)).Select(index => ids[index]).OrderBy(id => id).ToArray();

            private void ChangeCheck(object sender, Forms.ItemCheckEventArgs args)
            {
                if (updating) return;
                updating = true;
                try
                {
                    int checkedBranches = choices.CheckedIndices.Cast<int>().Count(index => index > 0 && index != args.Index);
                    if (args.Index == 0)
                    {
                        if (args.NewValue == Forms.CheckState.Checked)
                        {
                            for (int index = 1; index < choices.Items.Count; index++) choices.SetItemChecked(index, false);
                        }
                        else if (checkedBranches == 0) args.NewValue = Forms.CheckState.Checked;
                    }
                    else
                        choices.SetItemChecked(0, checkedBranches == 0 && args.NewValue == Forms.CheckState.Unchecked);
                }
                finally { updating = false; }
            }
        }
    }
}
