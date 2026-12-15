using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Station_System.PL
{
    public partial class LoginView : UserControl
    {
        internal event EventHandler LoginRequested;
        internal event EventHandler CancelRequested;
        internal event EventHandler CloseRequested;
        internal event EventHandler MinimizeRequested;
        internal event EventHandler DragRequested;
        internal event EventHandler PasswordEdited;

        public LoginView()
        {
            dataAcess.Presentation.InputFocus.Install();
            InitializeComponent();
        }

        internal void FocusInitialEditor()
        {
            if (string.IsNullOrWhiteSpace(cmb_username.Text)) FocusUsername();
            else FocusPassword(false);
        }

        internal void FocusUsername()
        {
            dataAcess.Presentation.NativeInputState.Focus(cmb_username);
            cmb_username.ApplyTemplate();
            var editor = cmb_username.Template.FindName("PART_EditableTextBox", cmb_username) as TextBox;
            editor?.Focus();
        }

        internal void FocusPassword(bool selectAll)
        {
            dataAcess.Presentation.NativeInputState.Focus(txt_password);
            if (selectAll) txt_password.SelectAll();
        }

        internal bool HandleDialogKey(bool accept)
        {
            if (cmb_branch.IsDropDownOpen)
            {
                cmb_branch.IsDropDownOpen = false;
                return true;
            }
            if (cmb_username.IsDropDownOpen)
            {
                if (accept && cmb_username.SelectedIndex < 0 && cmb_username.Items.Count == 1)
                    cmb_username.SelectedIndex = 0;
                cmb_username.IsDropDownOpen = false;
                return true;
            }
            if (accept)
            {
                if (button1.IsEnabled) LoginRequested?.Invoke(this, EventArgs.Empty);
            }
            else if (button2.IsEnabled) CancelRequested?.Invoke(this, EventArgs.Empty);
            return true;
        }

        private void Login_PreviewKeyDown(object sender, KeyEventArgs args)
        {
            if (Keyboard.Modifiers != ModifierKeys.None) return;
            if ((args.Key == Key.Down || args.Key == Key.Up) && cmb_username.IsKeyboardFocusWithin && cmb_username.HasItems)
            {
                args.Handled = true;
                cmb_username.IsDropDownOpen = true;
                int count = cmb_username.Items.Count;
                int index = cmb_username.SelectedIndex;
                cmb_username.SelectedIndex = args.Key == Key.Down ? (index + 1) % count : (index <= 0 ? count - 1 : index - 1);
                (cmb_username.ItemContainerGenerator.ContainerFromIndex(cmb_username.SelectedIndex) as ComboBoxItem)?.BringIntoView();
                return;
            }
            if (args.Key == Key.Enter) args.Handled = HandleDialogKey(true);
            else if (args.Key == Key.Escape) args.Handled = HandleDialogKey(false);
        }

        private void UsernameSuggestion_Click(object sender, MouseButtonEventArgs args)
        {
            int index = cmb_username.ItemContainerGenerator.IndexFromContainer((ComboBoxItem)sender);
            if (index < 0) return;
            args.Handled = true;
            cmb_username.SelectedIndex = index;
            cmb_username.IsDropDownOpen = false;
            FocusUsername();
        }

        private void Password_PasswordChanged(object sender, RoutedEventArgs args)
        {
            PasswordHint.Visibility = txt_password.Password.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
            PasswordEdited?.Invoke(this, EventArgs.Empty);
        }

        private void Password_FocusChanged(object sender, KeyboardFocusChangedEventArgs args)
        {
            PasswordFrame.BorderBrush = new SolidColorBrush(txt_password.IsKeyboardFocusWithin ? Color.FromRgb(0, 136, 240) : Color.FromRgb(167, 197, 236));
            PasswordFrame.BorderThickness = new Thickness(txt_password.IsKeyboardFocusWithin ? 2 : 1.5);
            PasswordFrame.Background = txt_password.IsKeyboardFocusWithin ? dataAcess.Presentation.InputFocus.Brush : new SolidColorBrush(Color.FromArgb(223,255,255,255));
        }

        private void Login_Click(object sender, RoutedEventArgs args) => LoginRequested?.Invoke(this, EventArgs.Empty);
        private void Cancel_Click(object sender, RoutedEventArgs args) => CancelRequested?.Invoke(this, EventArgs.Empty);
        private void Close_Click(object sender, RoutedEventArgs args) => CloseRequested?.Invoke(this, EventArgs.Empty);
        private void Minimize_Click(object sender, RoutedEventArgs args) => MinimizeRequested?.Invoke(this, EventArgs.Empty);
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs args)
        {
            DependencyObject source = args.OriginalSource as DependencyObject;
            while (source != null && !ReferenceEquals(source, WindowTitleBar))
            {
                if (source is Button) return;
                source = VisualTreeHelper.GetParent(source);
            }
            DragRequested?.Invoke(this, EventArgs.Empty);
        }

        private void LoginCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs args)
        {
            if (ReferenceEquals(args.OriginalSource, LoginCanvas)) DragRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
