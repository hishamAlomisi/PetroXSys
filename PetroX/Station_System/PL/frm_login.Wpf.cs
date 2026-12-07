using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using WpfControls = System.Windows.Controls;

namespace Station_System.PL
{
    public partial class frm_login
    {
        private LoginView loginView;
        private bool updatingLoginUser, updatingLoginPassword, invokingLogin;

        private static void RaiseLoginEvent(Control source, string method)
        {
            typeof(Control).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(source, new object[] { EventArgs.Empty });
        }

        private void InstallLoginView()
        {
            var sources = new Panel { Name = "loginDataSources", Visible = false, BindingContext = BindingContext };
            foreach (Control control in Controls.Cast<Control>().ToArray()) sources.Controls.Add(control);
            Controls.Add(sources);
            AcceptButton = null;
            CancelButton = null;
            RightToLeft = RightToLeft.No;
            RightToLeftLayout = false;
            DoubleBuffered = true;
            BackColor = PetroXBrand.Navy;
            loginView = new LoginView();
            Controls.Add(new ElementHost { Name = "loginScreen", Dock = DockStyle.Fill, Child = loginView, TabStop = true });
            BindLoginUsername();
            BindLoginPassword();
            BindLoginAction(button1, loginView.button1);
            BindLoginAction(button2, loginView.button2);
            lblDatabse.TextChanged += (sender, args) => loginView.lblDatabse.Text = lblDatabse.Text;
            loginView.lblDatabse.Text = lblDatabse.Text;
            loginView.LoginRequested += (sender, args) => InvokeLoginAction(button1);
            loginView.CancelRequested += (sender, args) => InvokeLoginAction(button2);
            loginView.CloseRequested += (sender, args) => RaiseLoginEvent(petroxClose, "OnClick");
            loginView.MinimizeRequested += (sender, args) => RaiseLoginEvent(petroxMinimize, "OnClick");
            loginView.DragRequested += (sender, args) => PetroXTitle_MouseDown(this, new MouseEventArgs(MouseButtons.Left, 1, 0, 0, 0));
            Shown += (sender, args) => loginView.FocusInitialEditor();
            float scale = DeviceDpi / 96f;
            Rectangle area = Screen.FromControl(this).WorkingArea;
            const double designRatio = 1158d / 992d;
            int width = (int)Math.Floor(Math.Min(1158 * scale, Math.Min(area.Width * 0.9, area.Height * 0.9 * designRatio)) * 0.6);
            ClientSize = new Size(width, (int)Math.Round(width / designRatio));
            UpdateLoginWindowRegion();
        }

        private void BindLoginUsername()
        {
            object catalog = null;
            string display = null, value = null;
            string selectedGroup = null;
            int count = -1;
            bool updatingBranch = false;
            System.Windows.Data.ListCollectionView suggestions = null;
            Action applyFilter = () =>
            {
                if (suggestions == null) return;
                string typed = loginView.cmb_username.Text ?? "";
                suggestions.Filter = item =>
                {
                    if (item is System.Data.DataRowView row)
                    {
                        if (!string.IsNullOrWhiteSpace(selectedGroup) && !string.IsNullOrWhiteSpace(value) && row.Row.Table.Columns.Contains(value) &&
                            !string.Equals(Convert.ToString(row[value]), selectedGroup, StringComparison.OrdinalIgnoreCase)) return false;
                        if (typed.Length == 0) return true;
                        return row.Row.Table.Columns.Contains(display) && Convert.ToString(row[display]).IndexOf(typed, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                            row.Row.Table.Columns.Contains("id") && Convert.ToString(row["id"]).StartsWith(dataAcess.Presentation.NumberBox.Normalize(typed), StringComparison.Ordinal);
                    }
                    if (typed.Length == 0) return true;
                    return Convert.ToString(item).IndexOf(typed, StringComparison.CurrentCultureIgnoreCase) >= 0;
                };
            };
            Action pull = () =>
            {
                if (updatingLoginUser || IsDisposed) return;
                updatingLoginUser = true;
                try
                {
                    var editor = loginView.cmb_username;
                    if (catalog != cmb_username.DataSource || display != cmb_username.DisplayMember || value != cmb_username.ValueMember ||
                        editor.ItemsSource == null || catalog == null && count != cmb_username.Items.Count)
                    {
                        catalog = cmb_username.DataSource;
                        display = cmb_username.DisplayMember;
                        value = cmb_username.ValueMember;
                        count = cmb_username.Items.Count;
                        editor.DisplayMemberPath = display;
                        editor.SelectedValuePath = value;
                        var entries = catalog is IListSource list ? list.GetList() : catalog as IEnumerable ?? cmb_username.Items.Cast<object>().ToArray();
                        suggestions = new System.Windows.Data.ListCollectionView(entries.Cast<object>().ToList());
                        editor.ItemsSource = suggestions;
                        var userTable = catalog as System.Data.DataTable ?? (catalog as System.Data.DataView)?.Table;
                        var branches = LoginUserCatalog.GetBranches(userTable);
                        string preferredGroup = selectedGroup;
                        if (string.IsNullOrWhiteSpace(preferredGroup) && cmb_username.SelectedItem is System.Data.DataRowView selectedRow &&
                            !string.IsNullOrWhiteSpace(value) && selectedRow.Row.Table.Columns.Contains(value))
                            preferredGroup = Convert.ToString(selectedRow[value]);
                        updatingBranch = true;
                        try
                        {
                            loginView.cmb_branch.ItemsSource = branches;
                            selectedGroup = branches.Any(branch => string.Equals(branch.GroupName, preferredGroup, StringComparison.OrdinalIgnoreCase))
                                ? preferredGroup : branches.FirstOrDefault()?.GroupName;
                            loginView.cmb_branch.SelectedIndex = branches.FindIndex(branch => string.Equals(branch.GroupName, selectedGroup, StringComparison.OrdinalIgnoreCase));
                        }
                        finally { updatingBranch = false; }
                    }
                    if (editor.Text != cmb_username.Text && suggestions != null)
                    { editor.IsDropDownOpen = false; }
                    editor.SelectedItem = cmb_username.SelectedItem;
                    editor.Text = cmb_username.Text;
                    editor.IsEnabled = cmb_username.Enabled;
                    applyFilter();
                }
                finally { updatingLoginUser = false; }
            };
            EventHandler changed = (sender, args) => pull();
            cmb_username.DataSourceChanged += changed;
            cmb_username.DisplayMemberChanged += changed;
            cmb_username.ValueMemberChanged += changed;
            cmb_username.SelectedIndexChanged += changed;
            cmb_username.SelectedValueChanged += changed;
            cmb_username.TextChanged += changed;
            cmb_username.EnabledChanged += changed;
            loginView.cmb_branch.SelectionChanged += (sender, args) =>
            {
                if (updatingBranch) return;
                selectedGroup = Convert.ToString(loginView.cmb_branch.SelectedValue);
                if (loginView.cmb_username.SelectedItem is System.Data.DataRowView selectedRow && !string.IsNullOrWhiteSpace(value) &&
                    selectedRow.Row.Table.Columns.Contains(value) && !string.Equals(Convert.ToString(selectedRow[value]), selectedGroup, StringComparison.OrdinalIgnoreCase))
                {
                    updatingLoginUser = true;
                    try { cmb_username.SelectedIndex = -1; cmb_username.Text = ""; loginView.cmb_username.SelectedItem = null; loginView.cmb_username.Text = ""; }
                    finally { updatingLoginUser = false; }
                }
                applyFilter();
                loginView.cmb_username.IsDropDownOpen = false;
            };
            loginView.cmb_username.DropDownOpened += changed;
            loginView.cmb_username.SelectionChanged += (sender, args) =>
            {
                if (updatingLoginUser) return;
                if (loginView.cmb_username.SelectedItem is System.Data.DataRowView selectedRow && !string.IsNullOrWhiteSpace(value) &&
                    selectedRow.Row.Table.Columns.Contains(value))
                {
                    selectedGroup = Convert.ToString(selectedRow[value]);
                    updatingBranch = true;
                    try { loginView.cmb_branch.SelectedIndex = loginView.cmb_branch.Items.Cast<LoginBranchOption>()
                        .Select((branch, index) => new { branch, index }).Where(item => string.Equals(item.branch.GroupName, selectedGroup, StringComparison.OrdinalIgnoreCase))
                        .Select(item => item.index).DefaultIfEmpty(-1).First(); }
                    finally { updatingBranch = false; }
                    applyFilter();
                }
                updatingLoginUser = true;
                try { cmb_username.SelectedIndex = cmb_username.Items.IndexOf(loginView.cmb_username.SelectedItem); }
                finally { updatingLoginUser = false; }
                pull();
            };
            loginView.cmb_username.AddHandler(WpfControls.Primitives.TextBoxBase.TextChangedEvent,
                new WpfControls.TextChangedEventHandler((sender, args) =>
                {
                    if (updatingLoginUser || !(args.OriginalSource is WpfControls.TextBox editor)) return;
                    updatingLoginUser = true;
                    try
                    {
                        string typed = editor.Text;
                        int caret = editor.CaretIndex;
                        cmb_username.Text = typed;
                        if (suggestions != null)
                        {
                            applyFilter();
                            loginView.cmb_username.IsDropDownOpen = editor.IsKeyboardFocusWithin && typed.Length > 0 && !suggestions.IsEmpty;
                            loginView.cmb_username.Text = typed;
                            editor.CaretIndex = Math.Min(caret, editor.Text.Length);
                        }
                    }
                    finally { updatingLoginUser = false; }
                }));
            loginView.cmb_username.GotKeyboardFocus += (sender, args) => RaiseLoginEvent(cmb_username, "OnEnter");
            loginView.cmb_username.LostKeyboardFocus += (sender, args) => RaiseLoginEvent(cmb_username, "OnLeave");
            IntPtr handle = cmb_username.Handle;
            pull();
        }

        private void BindLoginPassword()
        {
            Action pull = () =>
            {
                if (updatingLoginPassword || IsDisposed) return;
                updatingLoginPassword = true;
                try
                {
                    if (loginView.txt_password.Password != txt_password.Text) loginView.txt_password.Password = txt_password.Text;
                    loginView.txt_password.IsEnabled = txt_password.Enabled && !txt_password.ReadOnly;
                    loginView.txt_password.MaxLength = txt_password.MaxLength;
                }
                finally { updatingLoginPassword = false; }
            };
            txt_password.TextChanged += (sender, args) => pull();
            txt_password.EnabledChanged += (sender, args) => pull();
            txt_password.ReadOnlyChanged += (sender, args) => pull();
            loginView.PasswordEdited += (sender, args) =>
            {
                if (updatingLoginPassword) return;
                updatingLoginPassword = true;
                try { txt_password.Text = loginView.txt_password.Password; }
                finally { updatingLoginPassword = false; }
            };
            loginView.txt_password.GotKeyboardFocus += (sender, args) => RaiseLoginEvent(txt_password, "OnEnter");
            loginView.txt_password.LostKeyboardFocus += (sender, args) => RaiseLoginEvent(txt_password, "OnLeave");
            pull();
        }

        private static void BindLoginAction(PetroXButton source, WpfControls.Button target)
        {
            EventHandler pull = (sender, args) => { target.Content = source.Text; target.IsEnabled = source.Enabled; };
            source.TextChanged += pull;
            source.EnabledChanged += pull;
            pull(source, EventArgs.Empty);
        }

        private void InvokeLoginAction(PetroXButton action)
        {
            if (invokingLogin || action.IsDisposed || !action.Enabled) return;
            invokingLogin = true;
            try
            {
                cmb_username.Text = loginView.cmb_username.Text;
                txt_password.Text = loginView.txt_password.Password;
                if (action.CausesValidation && !Validate()) return;
                if (action.DialogResult != DialogResult.None) DialogResult = action.DialogResult;
                RaiseLoginEvent(action, "OnClick");
            }
            finally { invokingLogin = false; }
        }

        private void FocusUsername()
        {
            if (loginView == null) dataAcess.Presentation.NativeInputState.Focus(cmb_username);
            else loginView.FocusUsername();
        }

        private void FocusPassword()
        {
            if (loginView == null) { dataAcess.Presentation.NativeInputState.Focus(txt_password); txt_password.SelectAll(); }
            else loginView.FocusPassword(true);
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (loginView != null && (keyData == Keys.Enter || keyData == Keys.Escape))
                return loginView.HandleDialogKey(keyData == Keys.Enter);
            return base.ProcessCmdKey(ref message, keyData);
        }

        protected override void OnSizeChanged(EventArgs args)
        {
            base.OnSizeChanged(args);
            if (loginView != null && WindowState != FormWindowState.Minimized) UpdateLoginWindowRegion();
        }

        private void UpdateLoginWindowRegion()
        {
            if (ClientSize.Width < 2 || ClientSize.Height < 2) return;
            int diameter = Math.Min(Math.Min(ClientSize.Width, ClientSize.Height), (int)Math.Round(24 * DeviceDpi / 96f));
            using (var path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(ClientSize.Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(ClientSize.Width - diameter, ClientSize.Height - diameter, diameter, diameter, 0, 90);
                path.AddArc(0, ClientSize.Height - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                Region previous = Region;
                Region = new Region(path);
                previous?.Dispose();
            }
        }
    }
}
