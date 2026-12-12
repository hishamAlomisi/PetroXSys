using Station_System.PL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using Forms = System.Windows.Forms;

namespace dataAcess.Presentation
{
    public partial class AccountEntry : UserControl, Forms.IMessageFilter
    {
        private ListCollectionView items;
        private bool settingText;
        private string term = "";
        private UIElement ownerVisual;
        private Forms.Form ownerForm;
        public DailySalesPaymentAccount SelectedAccount { get; private set; }
        public event EventHandler SelectionChanged;
        public event EventHandler DropDownOpened;
        public event EventHandler DropDownClosed;
        public Action LookupAction {get;set;}
        public void SelectName(string name)
        {
            var catalog=items?.SourceCollection as List<DailySalesPaymentAccount>;
            Choose(catalog?.Find(a=>string.Equals(a.Name,name,StringComparison.CurrentCultureIgnoreCase)));
        }
        public TextBox Editor => Query;
        internal Action CaptureSelection()
        {
            long? id = SelectedAccount?.Id;
            string text = Query.Text;
            return () => {
                if (id.HasValue)
                {
                    if (SelectedAccount?.Id != id) SelectId(id.Value);
                }
                else if (SelectedAccount != null || Query.Text != text)
                {
                    Choose(null);
                    settingText = true;
                    try { Query.Text = text; Query.CaretIndex = text.Length; }
                    finally { settingText = false; }
                }
            };
        }
        public bool LookupEnabled { get => Lookup.IsEnabled; set => Lookup.IsEnabled=value; }
        public bool IsDropDownOpen => Results.IsOpen;

        public AccountEntry()
        {
            InitializeComponent();
            Query.TextChanged += OnTyping;
            Query.PreviewKeyDown += OnKey;
            Query.MouseDoubleClick += (s,e) => { e.Handled=true; OpenLookup(); };
            Query.LostKeyboardFocus += (s,e) => CloseList();
            Lookup.Click += (s,e) => OpenLookup();
            ShowList.Click += (s,e) =>
            {
                Query.Focus();
                if (Results.IsOpen) CloseList(); else ShowMatches("");
            };
            Matches.PreviewMouseLeftButtonUp += (s,e) =>
            {
                if (ItemsControl.ContainerFromElement(Matches,e.OriginalSource as DependencyObject) is ListBoxItem item)
                {
                    Choose((DailySalesPaymentAccount)item.Content);
                    e.Handled=true;
                }
            };
            Results.Opened += OnListOpened;
            Results.Closed += OnListClosed;
            IsVisibleChanged += (s,e) => { if (!IsVisible) CloseList(); };
            Unloaded += (s,e) => CloseList();
        }

        public void SetAccounts(List<DailySalesPaymentAccount> accounts)
        {
            Choose(null);
            RefreshAccounts(accounts);
        }

        public void RefreshAccounts(List<DailySalesPaymentAccount> accounts)
        {
            var selected = SelectedAccount;
            items = new ListCollectionView(accounts) { Filter = IsMatch };
            Matches.ItemsSource = items;
            if (selected != null) Choose(accounts.FirstOrDefault(account => account.Id == selected.Id));
            else if (Results.IsOpen) ShowMatches(Query.Text.Trim());
        }

        private bool IsMatch(object value)
        {
            var a=(DailySalesPaymentAccount)value;
            return AccountTypingSearch.Matches(a.Name,a.Number,term);
        }

        public void SelectId(object value)
        {
            long id;
            var catalog=items?.SourceCollection as List<DailySalesPaymentAccount>;
            Choose(long.TryParse(Convert.ToString(value),out id) ? catalog?.Find(a=>a.Id==id) : null);
        }

        public void Choose(DailySalesPaymentAccount account)
        {
            CloseList();
            var previous=SelectedAccount;
            SelectedAccount=account;
            settingText=true;
            try { Query.Text=account?.Name ?? ""; Query.CaretIndex=Query.Text.Length; }
            finally { settingText=false; }
            if(previous?.Id!=account?.Id) SelectionChanged?.Invoke(this,EventArgs.Empty);
        }

        private void OnTyping(object sender,TextChangedEventArgs e)
        {
            if (settingText) return;
            bool hadSelection=SelectedAccount!=null;
            SelectedAccount=null;
            if(hadSelection) SelectionChanged?.Invoke(this,EventArgs.Empty);
            ShowMatches(Query.Text.Trim());
        }

        private void ShowMatches(string filter)
        {
            if (items==null || !IsVisible || !IsEnabled) return;
            term=filter;
            items.Refresh();
            if (items.Count==0) { CloseList(); return; }
            double row=Math.Max(25,Math.Ceiling(FontSize*1.7+4));
            Matches.FontSize=FontSize;
            Matches.FontFamily=FontFamily;
            Matches.Tag=row;
            Matches.Height=Math.Min(6,items.Count)*row;
            Matches.SelectedIndex=-1;
            Results.IsOpen=true;
            Matches.ScrollIntoView(items.GetItemAt(0));
        }

        private void OnKey(object sender,KeyEventArgs e)
        {
            if (e.Key==Key.F2) { e.Handled=true; OpenLookup(); return; }
            if (e.Key==Key.Escape && Results.IsOpen) { CloseList(); e.Handled=true; return; }
            if (e.Key==Key.Down || e.Key==Key.Up)
            {
                if (!Results.IsOpen) ShowMatches(SelectedAccount!=null ? "" : Query.Text.Trim());
                if (!Results.IsOpen) return;
                Matches.SelectedIndex=Math.Max(0,Math.Min(items.Count-1,Matches.SelectedIndex+(e.Key==Key.Down ? 1 : -1)));
                Matches.ScrollIntoView(Matches.SelectedItem);
                e.Handled=true;
            }
            else if (Results.IsOpen && (e.Key==Key.Enter || e.Key==Key.Tab))
            {
                if (Matches.SelectedItem is DailySalesPaymentAccount chosen) Choose(chosen);
                else if (e.Key==Key.Enter) Choose((DailySalesPaymentAccount)items.GetItemAt(0));
                else CloseList();
                e.Handled=e.Key==Key.Enter;
            }
        }

        private void OpenLookup()
        {
            CloseList();
            if(LookupAction!=null){LookupAction();return;}
            if (!Lookup.IsEnabled || !IsEnabled || items==null) return;
            var accounts=(List<DailySalesPaymentAccount>)items.SourceCollection;
            var handle=(PresentationSource.FromVisual(this) as HwndSource)?.Handle ?? IntPtr.Zero;
            using(var dialog=new AccountSearchDialog(accounts, SelectedAccount==null ? Query.Text.Trim() : ""))
                if(dialog.ShowDialog(Forms.Control.FromChildHandle(handle)?.FindForm())==Forms.DialogResult.OK)
                    Choose(dialog.SelectedAccount);
            Query.Focus();
        }

        public void CloseList() { Results.IsOpen=false; }

        private void OnListOpened(object sender, EventArgs e)
        {
            DropDownOpened?.Invoke(this,EventArgs.Empty);
            var source = PresentationSource.FromVisual(this) as HwndSource;
            ownerVisual = source?.RootVisual as UIElement;
            if (ownerVisual != null) ownerVisual.PreviewMouseDown += OnHostMouseDown;
            if (source != null)
                ownerForm = Forms.Control.FromChildHandle(source.Handle)?.TopLevelControl as Forms.Form;
            if (ownerForm != null) ownerForm.Deactivate += OnOwnerDeactivate;
            Forms.Application.AddMessageFilter(this);
        }

        private void OnListClosed(object sender, EventArgs e)
        {
            DropDownClosed?.Invoke(this,EventArgs.Empty);
            Forms.Application.RemoveMessageFilter(this);
            if (ownerVisual != null) ownerVisual.PreviewMouseDown -= OnHostMouseDown;
            if (ownerForm != null) ownerForm.Deactivate -= OnOwnerDeactivate;
            ownerVisual = null;
            ownerForm = null;
        }

        private void OnOwnerDeactivate(object sender, EventArgs e) => CloseList();

        private void OnHostMouseDown(object sender, MouseButtonEventArgs e)
        {
            var source = e.OriginalSource as DependencyObject;
            if (source != null && PresentationSource.FromDependencyObject(source) == PresentationSource.FromVisual(Surface)
                && !new Rect(Surface.RenderSize).Contains(e.GetPosition(Surface))) CloseList();
        }

        // A hosted WPF popup also has to dismiss for clicks on WinForms tabs and menus.
        bool Forms.IMessageFilter.PreFilterMessage(ref Forms.Message m)
        {
            switch (m.Msg)
            {
                case 0x201: case 0x204: case 0x207: case 0xA1: case 0xA4: case 0x246:
                    var cursor=Forms.Control.MousePosition;
                    var point=new Point(cursor.X,cursor.Y);
                    if (!ContainsPoint(Surface,point) && !ContainsPoint(ResultsBorder,point)) CloseList();
                    break;
                case 0x1C:
                    if (m.WParam==IntPtr.Zero) CloseList();
                    break;
            }
            return false;
        }

        private static bool ContainsPoint(FrameworkElement element,Point screen)
        {
            return PresentationSource.FromVisual(element)!=null &&
                new Rect(element.RenderSize).Contains(element.PointFromScreen(screen));
        }
    }
}
