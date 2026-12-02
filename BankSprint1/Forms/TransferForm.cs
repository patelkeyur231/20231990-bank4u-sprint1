using System;
using System.Windows.Forms;
using BankSprint1.Controllers;
using BankSprint1.Models;

namespace BankSprint1.Forms
{
    /// <summary>
    /// Sprint 3, Task 4: branded dialog that lets a single customer move funds
    /// between two of their own accounts. The two ComboBoxes are filled with
    /// that customer's actual Account objects (not just text), which is what
    /// stops the user from typing an account number wrong - they can only ever
    /// pick an account that genuinely exists. All of the actual transfer logic
    /// lives in CustomerController.TransferFunds(); this Form only reads the two
    /// selections and the amount, then displays whatever status comes back.
    /// </summary>
    public partial class TransferForm : BaseForm
    {
        private readonly CustomerController customerController;
        private readonly Customer customer;

        /// <summary>The outcome of the last transfer attempted, shown back on MainForm's transaction history.</summary>
        public string ResultMessage { get; private set; }

        public TransferForm(CustomerController customerController, Customer customer)
            : base("Transfer Between Accounts")
        {
            InitializeComponent();
            this.customerController = customerController;
            this.customer = customer;

            foreach (Account account in customer.Accounts)
            {
                cmbSourceAccount.Items.Add(account);
                cmbDestinationAccount.Items.Add(account);
            }

            if (cmbSourceAccount.Items.Count > 0)
            {
                cmbSourceAccount.SelectedIndex = 0;
            }
            if (cmbDestinationAccount.Items.Count > 1)
            {
                cmbDestinationAccount.SelectedIndex = 1;
            }
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            Account sourceAccount = cmbSourceAccount.SelectedItem as Account;
            Account destinationAccount = cmbDestinationAccount.SelectedItem as Account;

            if (sourceAccount == null || destinationAccount == null)
            {
                lblError.Text = "Please choose both a source and a destination account.";
                return;
            }

            decimal amount;
            bool isValidNumber = decimal.TryParse(txtAmount.Text, out amount);
            if (!isValidNumber || amount <= 0)
            {
                lblError.Text = "Please enter a valid amount greater than zero.";
                return;
            }

            ResultMessage = customerController.TransferFunds(customer.CustomerNumber, sourceAccount, destinationAccount, amount);

            // Every failure path (see Customer.PerformTransfer) returns a message
            // starting with "Transfer Failed", so this is a reliable way to tell
            // success and failure apart without inspecting anything else.
            bool transferSucceeded = ResultMessage.StartsWith("Transfer Successful");
            if (!transferSucceeded)
            {
                lblError.ForeColor = System.Drawing.Color.Firebrick;
                lblError.Text = ResultMessage;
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
