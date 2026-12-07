using System.Collections.Generic;
using dataAcess.Presentation;

namespace dataAcess.forms
{
    public partial class frmSpending
    {
        private CustomerVoucherView view;
        private VoucherControlBindings voucherBindings;
        public RecordPage Page => view?.Page;

        private void InitializeVoucherScreen()
        {
            view = new CustomerVoucherView(false);
            Text = view.Page.Title;
            voucherBindings = new VoucherControlBindings(this, view, view.Page);
            voucherBindings.Text(txtNumber, view.Number, true);
            voucherBindings.Text(txtAmount, view.Amount);
            voucherBindings.Text(txtNote, view.Notes);
            voucherBindings.Text(txtMnawlat, view.Handler);
            voucherBindings.Choice(cmbCurrencies, view.Currency);
            voucherBindings.Choice(cmbBranch, view.Branch);
            voucherBindings.Account(cmbFund, view.FirstAccount);
            voucherBindings.Account(cmbAccount, view.SecondAccount);
            voucherBindings.Date(dtpDate, view.EntryDate);
            voucherBindings.Choice(cmbShowType, view.Filter.Mode);
            voucherBindings.Date(dtpShow, view.Filter.Date);
            voucherBindings.Check(chkUser, view.UserOnly);
            voucherBindings.Action(btnAdd, view.Add, true);
            voucherBindings.Action(btnEdit, view.Edit, true);
            voucherBindings.Action(btnDelete, view.Remove);
            voucherBindings.Action(btnRefersh, view.Refresh);
            voucherBindings.Action(buttonX1, view.Print);
            voucherBindings.Action(btnSearch, view.Search);
            voucherBindings.Action(btnClose, view.Exit);
            voucherBindings.Records(dgv);
        }

        void IHostedFormPermissions.ApplyRestrictedControls(ICollection<string> names) => voucherBindings.ApplyRestrictedControls(names);
    }

    public partial class frmSimpleTies
    {
        private CustomerVoucherView view;
        private VoucherControlBindings voucherBindings;
        public RecordPage Page => view?.Page;

        private void InitializeVoucherScreen()
        {
            view = new CustomerVoucherView(true);
            voucherBindings = new VoucherControlBindings(this, view, view.Page);
            voucherBindings.Text(txtNumber, view.Number, true);
            voucherBindings.Text(txtAmount, view.Amount);
            voucherBindings.Text(txtNote, view.Notes);
            voucherBindings.Choice(cmbCurrencies, view.Currency);
            voucherBindings.Choice(cmbBranch, view.Branch);
            voucherBindings.Account(cmbFromAccount, view.FirstAccount);
            voucherBindings.Account(cmbToAccount, view.SecondAccount);
            voucherBindings.Date(dtpDate, view.EntryDate);
            voucherBindings.Choice(cmbShowType, view.Filter.Mode);
            voucherBindings.Date(dtpShow, view.Filter.Date);
            voucherBindings.Check(chkUser, view.UserOnly);
            voucherBindings.Action(btnAdd, view.Add, true);
            voucherBindings.Action(btnEdit, view.Edit, true);
            voucherBindings.Action(btnDelete, view.Remove);
            voucherBindings.Action(btnRefersh, view.Refresh);
            voucherBindings.Action(buttonX1, view.Print);
            voucherBindings.Action(btnSearch, view.Search);
            voucherBindings.Action(btnClose, view.Exit);
            voucherBindings.Records(dgv);
        }

        void IHostedFormPermissions.ApplyRestrictedControls(ICollection<string> names) => voucherBindings.ApplyRestrictedControls(names);
    }
}
