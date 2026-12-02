using System;
using System.Windows.Forms;
using BankSprint1.Controllers;
using BankSprint1.Models;

namespace BankSprint1.Forms
{
    /// <summary>
    /// Sprint 3, Task 3: branded dialog that dynamically creates a brand new
    /// Account for a customer at runtime, growing their List&lt;Account&gt;
    /// (the One-to-Many relationship between Customer and Account) without the
    /// customer having to be re-created. The three "extra" fields (interest
    /// rate, overdraft limit, failed-transaction fee) show or hide depending on
    /// which account type is selected, since not every account type uses all
    /// three. All of the actual account creation happens in
    /// CustomerController.AddNewAccount() - this Form only collects the input.
    /// </summary>
    public partial class AddAccountForm : BaseForm
    {
        private readonly CustomerController customerController;
        private readonly Customer customer;

        public AddAccountForm(CustomerController customerController, Customer customer)
            : base("Add New Account")
        {
            InitializeComponent();
            this.customerController = customerController;
            this.customer = customer;

            cmbAccountType.Items.Add("Everyday");
            cmbAccountType.Items.Add("Investment");
            cmbAccountType.Items.Add("Omni");
            cmbAccountType.SelectedIndex = 0;
        }

        private void cmbAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string accountType = (string)cmbAccountType.SelectedItem;

            bool showInterestRate = accountType == "Investment" || accountType == "Omni";
            bool showOverdraftLimit = accountType == "Omni";
            bool showFailedFee = accountType == "Investment" || accountType == "Omni";

            lblInterestRateCaption.Visible = showInterestRate;
            txtInterestRate.Visible = showInterestRate;
            lblOverdraftLimitCaption.Visible = showOverdraftLimit;
            txtOverdraftLimit.Visible = showOverdraftLimit;
            lblFailedFeeCaption.Visible = showFailedFee;
            txtFailedFee.Visible = showFailedFee;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string accountType = (string)cmbAccountType.SelectedItem;

            decimal openingBalance;
            if (!decimal.TryParse(txtOpeningBalance.Text, out openingBalance) || openingBalance < 0)
            {
                lblError.Text = "Please enter a valid opening balance (zero or more).";
                return;
            }

            decimal interestRate = 0m;
            decimal overdraftLimit = 0m;
            decimal failedFee = 0m;

            if (txtInterestRate.Visible && !decimal.TryParse(txtInterestRate.Text, out interestRate))
            {
                lblError.Text = "Please enter a valid interest rate (e.g. 0.035 for 3.5%).";
                return;
            }

            if (txtOverdraftLimit.Visible && !decimal.TryParse(txtOverdraftLimit.Text, out overdraftLimit))
            {
                lblError.Text = "Please enter a valid overdraft limit.";
                return;
            }

            if (txtFailedFee.Visible && !decimal.TryParse(txtFailedFee.Text, out failedFee))
            {
                lblError.Text = "Please enter a valid failed-transaction fee.";
                return;
            }

            Account newAccount = customerController.AddNewAccount(customer.CustomerNumber, accountType,
                openingBalance, interestRate, overdraftLimit, failedFee);

            if (newAccount == null)
            {
                lblError.Text = "Could not create the account. Please try again.";
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
