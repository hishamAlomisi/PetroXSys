using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Station_System.PL;

namespace dataAcess.Presentation
{
	public sealed class AccountSearchDialog : dataAcess.BaseForm
	{
		private readonly List<DailySalesPaymentAccount> accounts;

		private readonly TextBox search;

		private readonly ListBox list;

		private readonly Button accept;

		public DailySalesPaymentAccount SelectedAccount { get; private set; }

		public AccountSearchDialog(List<DailySalesPaymentAccount> accounts, string initialSearch = null)
		{
			this.accounts = accounts;
			Text = "اختيار حساب";
			base.ClientSize = new Size(460, 390);
			base.StartPosition = FormStartPosition.CenterParent;
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.ShowInTaskbar = false;
			RightToLeft = RightToLeft.Yes;
			RightToLeftLayout = true;
			Font = new Font("Segoe UI", 10f);
			Label label = new Label
			{
				Text = "بحث باسم الحساب أو رقمه",
				Location = new Point(12, 10),
				Size = new Size(436, 25),
				TextAlign = ContentAlignment.MiddleLeft
			};
			search = new TextBox
			{
				Location = new Point(12, 39),
				Size = new Size(436, 28)
			};
			list = new ListBox
			{
				Location = new Point(12, 78),
				Size = new Size(436, 253),
				IntegralHeight = false,
				DisplayMember = "DisplayName"
			};
			accept = new Button
			{
				Text = "اختيار الحساب",
				Location = new Point(311, 344),
				Size = new Size(137, 34)
			};
			Button button = new Button
			{
				Text = "إلغاء",
				Location = new Point(210, 344),
				Size = new Size(93, 34),
				DialogResult = DialogResult.Cancel,
				CausesValidation = false
			};
			base.Controls.AddRange(new Control[5] { label, search, list, accept, button });
			base.AcceptButton = accept;
			base.CancelButton = button;
			search.TextChanged += delegate
			{
				FilterAccounts();
			};
			accept.Click += delegate
			{
				AcceptAccount();
			};
			list.DoubleClick += delegate
			{
				AcceptAccount();
			};
			if (string.IsNullOrEmpty(initialSearch)) FilterAccounts();
			else search.Text = initialSearch;
			if (initialSearch != null)
				Shown += delegate { AcceptButton = accept; CancelButton = button; search.Focus(); };
		}

		private void FilterAccounts()
		{
			string query = search.Text.Trim();
			list.DataSource = accounts.Where((DailySalesPaymentAccount a) => query.Length == 0 || (a.Name ?? string.Empty).IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0 || (a.Number ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
			accept.Enabled = list.Items.Count > 0;
		}

		private void AcceptAccount()
		{
			SelectedAccount = list.SelectedItem as DailySalesPaymentAccount;
			if (SelectedAccount != null)
			{
				base.DialogResult = DialogResult.OK;
				Close();
			}
		}
	}

}
