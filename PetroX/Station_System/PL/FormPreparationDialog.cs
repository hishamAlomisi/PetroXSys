using System;
using System.Drawing;
using System.Windows.Forms;

namespace Station_System.PL
{
    internal sealed class FormPreparationDialog : Form
    {
        private readonly Label status;
        private readonly Label count;
        private readonly ProgressBar progress;
        private bool finished;

        internal FormPreparationDialog(int total)
        {
            Text = "تهيئة الشاشات";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            ControlBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = SystemFonts.MessageBoxFont;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 112);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            status = new Label { Name = "currentScreen", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
            progress = new ProgressBar { Name = "preparedScreens", Dock = DockStyle.Fill, Maximum = total, Height = 18, Style = ProgressBarStyle.Continuous };
            count = new Label { Name = "preparedScreenCount", Dock = DockStyle.Fill, AutoSize = true, RightToLeft = RightToLeft.No, TextAlign = ContentAlignment.MiddleLeft };
            layout.Controls.Add(status, 0, 0);
            layout.Controls.Add(progress, 0, 1);
            layout.Controls.Add(count, 0, 2);
            Controls.Add(layout);
            SetPreparedCount(0);
        }

        internal void ShowPreparing(string caption, int completed)
        {
            status.Text = "جاري تهيئة " + caption + "…";
            SetPreparedCount(completed);
            Refresh();
        }

        internal void SetPreparedCount(int completed)
        {
            int total = progress.Maximum;
            if (progress.Value != completed)
            {
                // The themed control animates increases and paints decreases immediately.
                // Set both positions before the next paint so the fill tracks the completed count.
                if (completed == total) progress.Maximum = total + 1;
                progress.Value = completed + 1;
                progress.Value = completed;
                if (completed == total) progress.Maximum = total;
            }
            count.Text = $"{completed} / {total} ({completed * 100 / total}%)";
        }

        internal void ShowResult(int completed)
        {
            status.Text = completed == progress.Maximum
                ? "اكتملت تهيئة الشاشات"
                : "تعذر تهيئة بعض الشاشات. سيتم إعدادها عند فتحها.";
            Refresh();
        }

        internal void Finish()
        {
            if (IsDisposed) return;
            finished = true;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!finished && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        }
    }
}
