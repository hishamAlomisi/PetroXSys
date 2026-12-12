using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Station_System.PL
{
    public partial class frm_dashboard :dataAcess.BaseForm
    {
        private DashboardPeriod period = DashboardPeriod.Today();
        private DashboardSnapshot currentSnapshot;
        private readonly System.Windows.Forms.Timer shiftClock = new System.Windows.Forms.Timer { Interval = 1000 };
        private readonly Func<DashboardPeriod, CancellationToken, DashboardSnapshot> loadSnapshot;
        private CancellationTokenSource refreshCancellation;
        private DashboardPeriod queuedPeriod;
        private int queuedVersion;
        private bool refreshRunning;
        private int refreshVersion;
        private bool hasBeenShown;
        private bool hasSelectedPeriod;
        private readonly bool useConfiguredAccess;
        public bool DarkMode { get { return dashboardView.DarkMode; } }
        public DashboardPeriod SelectedPeriod { get { return period.Copy(); } }
        public frm_dashboard() : this(DashboardRepository.Load, true) { }
        internal frm_dashboard(Func<DashboardPeriod, CancellationToken, DashboardSnapshot> loader) : this(loader, false) { }
        private frm_dashboard(Func<DashboardPeriod, CancellationToken, DashboardSnapshot> loader, bool configuredAccess)
        {
            if (loader == null) throw new ArgumentNullException("loader");
            loadSnapshot = loader;
            useConfiguredAccess = configuredAccess;
            InitializeComponent();
            ApplyTheme(true);
            ApplyPeriod(period);
            hasSelectedPeriod = false;
            if (useConfiguredAccess) DashboardConfigurationRepository.Changed += ConfigurationChanged;
            shiftClock.Tick += delegate
            {
                if (currentSnapshot != null && DashboardShiftClock.Update(currentSnapshot.Operations, DateTime.Now))
                    dashboardView.SetSnapshot(currentSnapshot);
            };
        }
        public void ApplyPeriod(DashboardPeriod value)
        {
            if (value == null || value.Start > value.End) throw new ArgumentException("Invalid period.");
            period = value.Copy();
            hasSelectedPeriod = true;
            int version = ++refreshVersion;
            lblStatus.Text = "جاري تحميل الإحصائية • " + period.Caption;
            if (currentSnapshot == null) dashboardView.SetSnapshot(useConfiguredAccess ? DashboardRepository.EmptyConfigured(period, lblStatus.Text) : DashboardSnapshot.Empty(period.End, lblStatus.Text));
            if (hasBeenShown) RefreshAsync(period, version);
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            hasBeenShown = true;
            shiftClock.Start();
            if (useConfiguredAccess && !DashboardConfigurationRepository.CanShowDashboard()) { ReloadConfiguration(); return; }
            RefreshAsync(period, refreshVersion);
        }
        private void ConfigurationChanged(object sender, EventArgs e)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                if (IsHandleCreated) BeginInvoke((MethodInvoker)ReloadConfiguration);
                return;
            }
            ReloadConfiguration();
        }
        public void ReloadConfiguration()
        {
            if (IsDisposed || Disposing) return;
            ++refreshVersion;
            queuedPeriod = null;
            if (refreshCancellation != null) refreshCancellation.Cancel();
            currentSnapshot = null;
            lblStatus.Text = "جاري تحديث إعدادات الإحصائية";
            dashboardView.SetSnapshot(DashboardRepository.EmptyConfigured(period, lblStatus.Text));
            if (useConfiguredAccess && !DashboardConfigurationRepository.CanShowDashboard())
            {
                lblStatus.Text = "لم يُسمح بعرض الإحصائية لهذا المستخدم";
                currentSnapshot = DashboardRepository.EmptyConfigured(period, lblStatus.Text);
                currentSnapshot.Loaded = true;
                dashboardView.SetSnapshot(currentSnapshot);
                shiftClock.Stop();
                return;
            }
            if (hasBeenShown) { shiftClock.Start(); RefreshAsync(period, refreshVersion); }
        }
        private void RefreshAsync(DashboardPeriod requested, int version)
        {
            if (IsDisposed || Disposing) return;
            queuedPeriod = requested.Copy();
            queuedVersion = version;
            if (refreshCancellation != null) refreshCancellation.Cancel();
            if (!refreshRunning) ProcessRefreshQueueAsync();
        }
        private async void ProcessRefreshQueueAsync()
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
            if (refreshRunning || IsDisposed || Disposing) return;
            refreshRunning = true;
            try
            {
                while (queuedPeriod != null && !IsDisposed && !Disposing)
                {
                    DashboardPeriod selection=queuedPeriod;
                    int version=queuedVersion;
                    queuedPeriod=null;
                    var cancellation=new CancellationTokenSource();
                    refreshCancellation=cancellation;
                    DashboardSnapshot snapshot=null;
                    try
                    {
                        snapshot=await Task.Run(()=>loadSnapshot(selection,cancellation.Token),cancellation.Token);
                    }
                    catch(OperationCanceledException) { }
                    catch(Exception) { }
                    finally
                    {
                        if(Object.ReferenceEquals(refreshCancellation,cancellation)) refreshCancellation=null;
                    }
                    bool cancelled=cancellation.IsCancellationRequested;
                    cancellation.Dispose();
                    if(cancelled || IsDisposed || Disposing || version!=refreshVersion) continue;
                    if(snapshot!=null)
                    {
                        DashboardShiftClock.Update(snapshot.Operations,DateTime.Now);
                        if(snapshot.Loaded || currentSnapshot==null)
                        {
                            currentSnapshot=snapshot;
                            dashboardView.SetSnapshot(snapshot);
                        }
                    }
                    bool loaded=snapshot!=null && snapshot.Loaded;
                    lblStatus.Text=(loaded?"تم تحديث الإحصائية • ":"تعذر التحديث • ")+selection.Caption;
                    string status=snapshot!=null?snapshot.Status:"تعذر تحميل الإحصائية؛ تحقق من الاتصال بقاعدة البيانات";
                    tips.SetToolTip(lblStatus,status+(!loaded && currentSnapshot!=null && currentSnapshot.Loaded
                        ?" • لا يزال العرض السابق محفوظًا: "+currentSnapshot.Status:""));
                }
            }
            finally { refreshRunning=false; }
        }
        private void Period_Click(object sender, EventArgs e)
        {
            using (var dialog = new DashboardPeriodDialog(period, DarkMode))
                if (dialog.ShowDialog(this) == DialogResult.OK) ApplyPeriod(dialog.Selection);
        }
        private void Theme_Click(object sender, EventArgs e) { ApplyTheme(!DarkMode); }
        private void Refresh_Click(object sender, EventArgs e)
        {
            bool selected = hasSelectedPeriod;
            ApplyPeriod(selected ? period : DashboardPeriod.Today());
            hasSelectedPeriod = selected;
        }
        private void ApplyTheme(bool dark)
        {
            dashboardView.DarkMode = dark;
            BackColor = toolbar.BackColor = dark ? PetroXBrand.Navy : Color.FromArgb(239, 245, 251);
            lblDate.ForeColor = dark ? Color.White : PetroXBrand.Navy;
            lblStatus.ForeColor = dark ? Color.FromArgb(166, 197, 229) : Color.FromArgb(89, 112, 139);
            foreach (var button in new[] { btnTheme, btnPeriod, btnRefresh })
            {
                button.BackColor = dark ? Color.FromArgb(18, 53, 93) : Color.White;
                button.FlatAppearance.MouseOverBackColor = dark ? Color.FromArgb(28, 77, 127) : Color.FromArgb(218, 235, 250);
                button.ForeColor = dark ? Color.FromArgb(125, 211, 255) : PetroXBrand.Navy;
            }
            var previous = btnTheme.Image;
            btnTheme.Image = PetroXIcons.Create(dark ? "sun" : "moon", 23, btnTheme.ForeColor);
            if (previous != null) previous.Dispose();
            previous = btnPeriod.Image;
            btnPeriod.Image = PetroXIcons.Create("calendar", 23, btnPeriod.ForeColor);
            if (previous != null) previous.Dispose();
            btnTheme.AccessibleName = dark ? "التبديل إلى الوضع الفاتح" : "التبديل إلى الوضع الداكن";
            tips.SetToolTip(btnTheme, btnTheme.AccessibleName);
            tips.SetToolTip(btnPeriod, "تحديد تاريخ ونوع عرض الإحصائية");
            tips.SetToolTip(btnRefresh, "تحديث البيانات");
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (useConfiguredAccess) DashboardConfigurationRepository.Changed -= ConfigurationChanged;
                ++refreshVersion;
                queuedPeriod=null;
                if(refreshCancellation!=null) refreshCancellation.Cancel();
                currentSnapshot=null;
                shiftClock.Stop();
                shiftClock.Dispose();
                if (btnTheme != null && btnTheme.Image != null) btnTheme.Image.Dispose();
                if (btnPeriod != null && btnPeriod.Image != null) btnPeriod.Image.Dispose();
                if (refreshIconFont != null) refreshIconFont.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
