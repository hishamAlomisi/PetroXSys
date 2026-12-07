using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

internal static class LoginDesignRegression
{
    private static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private static Assembly product;
    private static int passed;
    private static readonly List<string> failures = new List<string>();

    private static void Check(bool valid, string description)
    {
        if (valid) passed++;
        else { failures.Add(description); Console.Error.WriteLine(description); }
    }

    private static Forms.Form CreateLogin()
    {
        var form = (Forms.Form)Activator.CreateInstance(product.GetType("Station_System.PL.frm_login", true),
            BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { false }, null);
        form.ShowInTaskbar = false;
        form.TopMost = false;
        form.Opacity = 0;
        form.StartPosition = Forms.FormStartPosition.Manual;
        form.Location = new System.Drawing.Point(-30000, -30000);
        return form;
    }

    private static Forms.Control Source(Forms.Form form, string name) { return form.Controls.Find(name, true).Single(); }
    private static T ViewControl<T>(FrameworkElement view, string name) where T : FrameworkElement { return (T)view.FindName(name); }

    private static void Drain(FrameworkElement view)
    {
        Forms.Application.DoEvents();
        view.UpdateLayout();
        view.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(delegate { }));
        Forms.Application.DoEvents();
    }

    private static Rect Bounds(FrameworkElement element, FrameworkElement root)
    { return element.TransformToAncestor(root).TransformBounds(new Rect(element.RenderSize)); }

    private static void Capture(FrameworkElement view, string path)
    {
        var image = new RenderTargetBitmap((int)Math.Ceiling(view.ActualWidth), (int)Math.Ceiling(view.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        image.Render(view);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using (var stream = File.Create(path)) encoder.Save(stream);
    }

    private static void Click(Button button) { button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); }

    private static void DialogKey(FrameworkElement view, bool accept) { view.GetType().GetMethod("HandleDialogKey", Flags).Invoke(view, new object[] { accept }); }

    private static void Geometry(FrameworkElement view, string context)
    {
        var names = new[] { "cmb_branch", "cmb_username", "txt_password", "button1", "button2", "petroxClose", "petroxMinimize", "lblDatabse", "WindowTitleBar", "TitleText", "LoginCardArtwork" };
        var root = new Rect(new Size(view.ActualWidth, view.ActualHeight));
        foreach (string name in names)
        {
            var editor = ViewControl<FrameworkElement>(view, name);
            Rect bounds = Bounds(editor, view);
            Check(editor.IsVisible && bounds.Width > 12 && bounds.Height > 10 && root.Contains(bounds), context + ": visible reachable " + name);
        }
        Rect branch = Bounds(ViewControl<FrameworkElement>(view, "cmb_branch"), view);
        Rect username = Bounds(ViewControl<FrameworkElement>(view, "cmb_username"), view);
        Rect password = Bounds(ViewControl<FrameworkElement>(view, "PasswordFrame"), view);
        Rect login = Bounds(ViewControl<FrameworkElement>(view, "button1"), view);
        Rect cancel = Bounds(ViewControl<FrameworkElement>(view, "button2"), view);
        Rect titleBar = Bounds(ViewControl<FrameworkElement>(view, "WindowTitleBar"), view);
        Rect artwork = Bounds(ViewControl<FrameworkElement>(view, "Artwork"), view);
        Rect card = Bounds(ViewControl<FrameworkElement>(view, "LoginCardArtwork"), view);
        Check(Math.Abs(branch.Left - username.Left) < 2 && Math.Abs(branch.Width - username.Width) < 2 &&
                Math.Abs(username.Left - password.Left) < 2 && Math.Abs(username.Width - password.Width) < 2, context + ": branch and credential fields align");
        Check(branch.Bottom < username.Top && username.Bottom < password.Top && password.Bottom < login.Top && Math.Abs(login.Top - cancel.Top) < 2,
            context + ": fields and side-by-side actions never overlap");
        Check(cancel.Right < login.Left && login.Right <= username.Right + 2 && Math.Abs(password.Width - username.Width) < 2,
            context + ": compact actions fit inside the aligned credential fields");
        Check(username.Left > root.Width * 0.4 && cancel.Bottom < root.Height * 0.88,
            context + ": credential card stays on the right with the artwork footer clear");
        Check(Math.Abs(titleBar.Left - artwork.Left) < 2 && Math.Abs(titleBar.Top - artwork.Top) < 2 &&
                Math.Abs(titleBar.Width - artwork.Width) < 2 && titleBar.Height < artwork.Height * 0.1,
            context + ": compact title bar spans the top without changing the login canvas size");
        Check(card.Contains(branch) && card.Contains(cancel), context + ": branch and actions stay on the supplied login card");
    }

    private static void CheckBindings(Forms.Form form, FrameworkElement view)
    {
        var sourceUser = (Forms.ComboBox)Source(form, "cmb_username");
        var sourcePassword = (Forms.TextBox)Source(form, "txt_password");
        var branch = ViewControl<ComboBox>(view, "cmb_branch");
        branch.ApplyTemplate();
        var branchText = (TextBlock)branch.Template.FindName("BranchSelectionText", branch);
        var username = ViewControl<ComboBox>(view, "cmb_username");
        var password = ViewControl<PasswordBox>(view, "txt_password");
        var users = new DataTable();
        users.Columns.Add("userName"); users.Columns.Add("usergroupName"); users.Columns.Add("id",typeof(int));
        users.Rows.Add("مستخدم تجريبي", "verification-group-one",17);
        users.Rows.Add("مستخدم آخر", "verification-group-two",29);
        var find=form.GetType().Assembly.GetType("Station_System.PL.LoginUserCatalog",true).GetMethod("Find",Flags);
        Check(ReferenceEquals(find.Invoke(null,new object[]{users,"17"}),users.Rows[0]),"numeric user ID resolves to its canonical username");
        Check(ReferenceEquals(find.Invoke(null,new object[]{users,"٢٩"}),users.Rows[1]),"Arabic user ID digits resolve to the same user");
        Check(ReferenceEquals(find.Invoke(null,new object[]{users," مستخدم آخر "}),users.Rows[1]),"typed username resolves to its canonical user");
        Check(find.Invoke(null,new object[]{users,"999999"})==null && find.Invoke(null,new object[]{users,"اسم غير موجود"})==null,"unknown user IDs and names are rejected before password validation");
        sourceUser.DisplayMember = "userName";
        sourceUser.ValueMember = "usergroupName";
        sourceUser.DataSource = users;
        sourceUser.SelectedIndex = 0;
        Drain(view);
        Check(branch.Items.Count == 2 && branch.SelectedValuePath == "GroupName" &&
                branchText.Text == "verification-group-one", "branch selector is populated from user groups");
        Check(username.Items.Count == 1 && username.DisplayMemberPath == "userName" && username.SelectedValuePath == "usergroupName" &&
                Convert.ToString(branch.SelectedValue) == "verification-group-one", "selected branch filters the username catalog");
        Check(username.Text == sourceUser.Text && Convert.ToString(username.SelectedValue) == "verification-group-one", "source username and group selection reach WPF");
        username.SelectedIndex = 0;
        Check(sourceUser.SelectedIndex == 0 && Convert.ToString(sourceUser.SelectedValue) == "verification-group-one", "WPF selection preserves the original group value");
        branch.SelectedIndex = 1;
        Drain(view);
        Check(username.Items.Count == 1 && Convert.ToString(((System.Data.DataRowView)username.Items[0])["usergroupName"]) == "verification-group-two" && sourceUser.SelectedIndex == -1,
            "changing branch filters users and clears a user from the previous branch");
        username.ApplyTemplate();
        var text = (TextBox)username.Template.FindName("PART_EditableTextBox", username);
        text.Text = "اسم مكتوب";
        Drain(view);
        Check(sourceUser.Text == text.Text, "typing a username updates the original editor");
        text.Text="آخر";Drain(view);
        Check(username.Items.Count==1,"username suggestions filter the selected branch while typing");
        username.SelectedIndex=0;
        Check(sourceUser.SelectedIndex==1 && sourceUser.Text=="مستخدم آخر","filtered suggestions preserve the original user selection");
        text.Text="29";Drain(view);
        Check(username.Items.Count==1,"username suggestions also find a numeric user ID");
        sourceUser.Text = "مستخدم آخر";
        Drain(view);
        Check(username.Text == sourceUser.Text, "remembered usernames remain synchronized");
        Rect firstCharacter = text.GetRectFromCharacterIndex(0);
        Point caret = text.TransformToAncestor(view).Transform(firstCharacter.TopLeft);
        Rect editorBounds = Bounds(text, view);
        Check(!firstCharacter.IsEmpty && caret.X > editorBounds.Right - editorBounds.Width * 0.2, "typed Arabic usernames align with the right-side hint");
        string fixturePassword = "verification-" + Guid.NewGuid().ToString("N");
        password.Password = fixturePassword;
        Check(sourcePassword.Text == fixturePassword, "WPF password updates the original credential source");
        sourcePassword.Text = "";
        Check(password.Password.Length == 0 && ViewControl<FrameworkElement>(view, "PasswordHint").Visibility == Visibility.Visible, "clearing a password restores its hint");
        sourcePassword.Text = fixturePassword;
        Check(password.Password == sourcePassword.Text && sourcePassword.UseSystemPasswordChar && password.PasswordChar == '●', "password display stays masked");
        sourcePassword.Text = "";
        sourcePassword.ReadOnly = true;
        Check(!password.IsEnabled, "password read-only state reaches WPF");
        sourcePassword.ReadOnly = false;
        sourceUser.Enabled = false;
        Check(!username.IsEnabled, "username enabled state reaches WPF");
        sourceUser.Enabled = true;
        Source(form, "lblDatabse").Text = "قاعدة البيانات: بيئة التحقق";
        Check(ViewControl<TextBlock>(view, "lblDatabse").Text == Source(form, "lblDatabse").Text, "database connection status remains available");
    }

    private static void CheckActions(Forms.Form form, FrameworkElement view)
    {
        Forms.Control sourceLogin = Source(form, "button1"), sourceCancel = Source(form, "button2");
        EventHandler originalLogin = (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), form, form.GetType().GetMethod("button1_Click", Flags));
        EventHandler originalCancel = (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), form, form.GetType().GetMethod("button2_Click", Flags));
        sourceLogin.Click -= originalLogin;
        sourceCancel.Click -= originalCancel;
        int logins = 0, cancellations = 0;
        sourceLogin.Click += delegate { logins++; };
        sourceCancel.Click += delegate { cancellations++; };
        try
        {
            Click(ViewControl<Button>(view, "button1"));
            Check(logins == 1, "WPF login invokes the existing button event once");
            DialogKey(view, true);
            Check(logins == 2, "Enter invokes the existing login action once");
            sourceLogin.Enabled = false;
            DialogKey(view, true);
            Check(!ViewControl<Button>(view, "button1").IsEnabled && logins == 2, "a disabled login action cannot run through Enter");
            sourceLogin.Enabled = true;
            var username = ViewControl<ComboBox>(view, "cmb_username");
            var popup = (Popup)username.Template.FindName("PART_Popup", username);
            var popupChild = (FrameworkElement)popup.Child;
            popupChild.Opacity = 0;
            username.IsDropDownOpen = true;
            Drain(view);
            Check(username.IsDropDownOpen && popup.IsOpen && username.Items.Count == 1, "the real username drop-down opens with the selected branch catalog");
            Point start = popupChild.PointToScreen(new Point(0, 0));
            Point end = popupChild.PointToScreen(new Point(popupChild.ActualWidth, 0));
            Point fieldStart = username.PointToScreen(new Point(0, 0));
            Point fieldEnd = username.PointToScreen(new Point(username.ActualWidth, 0));
            double ratio = (end.X - start.X) / (fieldEnd.X - fieldStart.X);
            Console.WriteLine("Username popup width ratio=" + ratio.ToString("F3"));
            Check(Math.Abs(ratio - 1) < 0.05, "the drop-down scales with its username field");
            DialogKey(view, true);
            Check(!username.IsDropDownOpen && logins == 2, "Enter closes the open catalog without logging in");
            username.IsDropDownOpen = true;
            Drain(view);
            DialogKey(view, false);
            Check(!username.IsDropDownOpen && cancellations == 0, "Escape first closes an open username catalog");
            Click(ViewControl<Button>(view, "button2"));
            Check(cancellations == 1 && form.DialogResult == Forms.DialogResult.Cancel, "cancel invokes the existing event and dialog result");
            DialogKey(view, false);
            Check(cancellations == 2, "Escape invokes the existing cancel event");
            popupChild.Opacity = 1;
        }
        finally
        {
            sourceLogin.Click += originalLogin;
            sourceCancel.Click += originalCancel;
        }
    }

    private static void CheckDisplayIsolation(Forms.Form form, FrameworkElement view)
    {
        var before = new[] { "cmb_username", "txt_password", "button1", "button2" }.Select(name => Bounds(ViewControl<FrameworkElement>(view, name), view)).ToArray();
        Type display = product.GetType("Station_System.PetroXDisplay", true);
        Type preferences = product.GetType("Station_System.DisplayPreferences", true);
        object settings = preferences.GetMethod("CreateDefaults", Flags).Invoke(null, null);
        settings.GetType().GetProperty("ScreenDesignPercent").SetValue(settings, 70, null);
        foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button" })
        {
            object style = settings.GetType().GetProperty(category).GetValue(settings, null);
            style.GetType().GetProperty("FontSize").SetValue(style, 18f, null);
        }
        display.GetField("current", Flags).SetValue(null, settings);
        display.GetMethod("Apply", Flags).Invoke(null, new object[] { form });
        Drain(view);
        var after = new[] { "cmb_username", "txt_password", "button1", "button2" }.Select(name => Bounds(ViewControl<FrameworkElement>(view, name), view)).ToArray();
        Check(before.SequenceEqual(after), "record display settings cannot change the login design");
    }

    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs request)
        {
            string path = Path.Combine(runtime, new AssemblyName(request.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        try
        {
            Forms.Application.EnableVisualStyles();
            Forms.Application.SetUnhandledExceptionMode(Forms.UnhandledExceptionMode.ThrowException);
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            Type display = product.GetType("Station_System.PetroXDisplay", true);
            object defaults = product.GetType("Station_System.DisplayPreferences", true).GetMethod("CreateDefaults", Flags).Invoke(null, null);
            display.GetField("current", Flags).SetValue(null, defaults);
            using (Forms.Form form = CreateLogin())
            {
                var host = form.Controls.OfType<System.Windows.Forms.Integration.ElementHost>().Single();
                var view = (FrameworkElement)host.Child;
                Check(form.ClientSize.Width <= Forms.Screen.PrimaryScreen.WorkingArea.Width && form.ClientSize.Height <= Forms.Screen.PrimaryScreen.WorkingArea.Height, "initial login size fits the working area");
                form.Show();
                Drain(view);
                Check(form.GetType().GetField("BL", Flags).GetValue(form) == null, "geometry verification does not initialize database access");
                Check(!Source(form, "loginDataSources").Visible && host.Visible && host.Dock == Forms.DockStyle.Fill, "one WPF host owns the visible login screen");
                Check(form.Controls.Find("recordFormSurface", true).Length == 0, "login remains independent from record pages");
                var image = ViewControl<Image>(view, "Artwork").Source as BitmapSource;
                Check(image != null && image.PixelWidth == 1158 && image.PixelHeight == 992, "the supplied login background is embedded at full resolution");
                var card = ViewControl<Image>(view, "LoginCardArtwork").Source as BitmapSource;
                Check(card != null && card.PixelWidth == 467 && card.PixelHeight == 654, "the transparent login card is embedded at full resolution");
                foreach (var size in new[] { new System.Drawing.Size(1253, 1119), new System.Drawing.Size(1152, 1029), new System.Drawing.Size(960, 857), new System.Drawing.Size(768, 686), new System.Drawing.Size(1280, 720) })
                {
                    form.ClientSize = size;
                    Drain(view);
                    Geometry(view, size.Width + "x" + size.Height);
                    Capture(view, Path.Combine(output, "login-" + size.Width + "x" + size.Height + ".png"));
                }
                form.ClientSize = new System.Drawing.Size(1152, 1029);
                Drain(view);
                CheckBindings(form, view);
                Geometry(view, "bound login");
                Capture(view, Path.Combine(output, "login-bound.png"));
                CheckDisplayIsolation(form, view);
                CheckActions(form, view);
                Click(ViewControl<Button>(view, "petroxMinimize"));
                Check(form.WindowState == Forms.FormWindowState.Minimized, "the minimize action preserves its original behavior");
                form.WindowState = Forms.FormWindowState.Normal;
            }
            using (Forms.Form form = CreateLogin())
            {
                form.Show();
                var view = (FrameworkElement)form.Controls.OfType<System.Windows.Forms.Integration.ElementHost>().Single().Child;
                Drain(view);
                Click(ViewControl<Button>(view, "petroxClose"));
                Check(form.IsDisposed || !form.Visible, "the header close action closes the login form");
            }
            File.WriteAllText(Path.Combine(output, "login-results.json"), "{\"Passed\":" + passed + ",\"Failed\":" + failures.Count + ",\"DatabaseAccess\":false,\"UserSettingsModified\":false}");
            Console.WriteLine("Passed=" + passed + " Failed=" + failures.Count);
            return failures.Count == 0 ? 0 : 1;
        }
        catch (Exception error)
        {
            File.WriteAllText(Path.Combine(output, "failure.txt"), error.ToString());
            Console.Error.WriteLine(error);
            return 1;
        }
    }
}
