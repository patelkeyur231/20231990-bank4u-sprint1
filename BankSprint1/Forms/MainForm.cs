using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using BankSprint1.Models;
using BankSprint1.Controllers;

namespace BankSprint1.Forms
{
    public partial class MainForm : BaseForm
    {
        // Sprint 2: the Form no longer owns a List<Customer> of its own.
        // Every customer record lives inside the Controller; this Form only
        // ever asks the Controller for what it needs to display.
        private readonly CustomerController customerController = new CustomerController();
        private Customer currentCustomer;
        private Account selectedAccount;

        // Sprint 3, Task 5: where the whole customer/account list is saved to and
        // loaded from as JSON. Kept next to the .exe so it is easy to find.
        private readonly string dataFilePath = Path.Combine(Application.StartupPath, "bank_data.json");

        public MainForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Sprint 3, Task 5: runs once when the application first opens. Loads
        /// whatever was saved last time from the JSON file; if this is the very
        /// first run (no file exists yet), the Controller comes back empty, so
        /// the original Sprint 1/2 demo data is seeded instead.
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            customerController.LoadFromFile(dataFilePath);

            if (customerController.GetCustomerCount() == 0)
            {
                SeedDemoData();
            }

            PopulateCustomerList();
        }

        /// <summary>
        /// Sprint 3, Task 5: runs automatically whenever the application is
        /// closing (window closed, Alt+F4, etc.) and saves the entire current
        /// state - every customer and every account - back to the JSON file, so
        /// it is there again the next time the application opens.
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            customerController.SaveToFile(dataFilePath);
        }

        private void SeedDemoData()
        {
            customerController.CreateCustomer("C-1001", "John Appleseed", "john.appleseed@example.com", false);
            customerController.AddAccountToCustomer("C-1001", new EverydayAccount("EDA-1001", 500m));
            customerController.AddAccountToCustomer("C-1001", new InvestmentAccount("INV-1001", 2500m, 0.035m, 25m));
            customerController.AddAccountToCustomer("C-1001", new OmniAccount("OMN-1001", 1500m, 0.02m, 500m, 35m));

            customerController.CreateCustomer("C-2001", "Priya Nair", "priya.nair@bank4u.com", true);
            customerController.AddAccountToCustomer("C-2001", new EverydayAccount("EDA-2001", 800m));
            customerController.AddAccountToCustomer("C-2001", new InvestmentAccount("INV-2001", 5000m, 0.04m, 25m));
            customerController.AddAccountToCustomer("C-2001", new OmniAccount("OMN-2001", 3000m, 0.025m, 750m, 35m));
        }

        /// <summary>
        /// Refreshes the customer dropdown from the Controller. Called at start-up
        /// and again after the Manage Customers form closes, so any add/edit/delete
        /// made there is immediately reflected here.
        /// </summary>
        private void PopulateCustomerList()
        {
            cmbCustomer.Items.Clear();

            List<Customer> allCustomers = customerController.GetAllCustomers();
            foreach (Customer c in allCustomers)
            {
                cmbCustomer.Items.Add(c.Name + " - " + c.RoleLabel);
            }

            if (cmbCustomer.Items.Count > 0)
            {
                cmbCustomer.SelectedIndex = 0;
            }
            else
            {
                // Every customer has been deleted - clear everything else down too.
                currentCustomer = null;
                selectedAccount = null;
                lstAccounts.Items.Clear();
                lstTransactionHistory.Items.Clear();
                ClearAccountCard();
            }
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedIndex < 0) return;

            currentCustomer = customerController.GetCustomerByIndex(cmbCustomer.SelectedIndex);
            selectedAccount = null;
            lstTransactionHistory.Items.Clear();

            lstAccounts.Items.Clear();
            if (currentCustomer != null)
            {
                foreach (Account account in currentCustomer.Accounts)
                {
                    lstAccounts.Items.Add(account.AccountTypeName);
                }
            }

            ClearAccountCard();

            if (lstAccounts.Items.Count > 0)
            {
                lstAccounts.SelectedIndex = 0;
            }
        }

        private void lstAccounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentCustomer == null || lstAccounts.SelectedIndex < 0) return;

            selectedAccount = currentCustomer.Accounts[lstAccounts.SelectedIndex];
            RefreshAccountCard();
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!TryGetAmount(out amount)) return;

            string status = currentCustomer.PerformDeposit(selectedAccount, amount);
            RefreshAccountCard();
            LogTransaction("Deposit " + amount.ToString("C") + " to " + selectedAccount.AccountTypeName + ": " + status);
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!TryGetAmount(out amount)) return;

            // Customer.PerformWithdrawal catches any BankingException raised deep
            // inside Account.Withdraw() and turns it back into a plain status
            // string, so this Form never needs its own try/catch here.
            string status = currentCustomer.PerformWithdrawal(selectedAccount, amount);
            RefreshAccountCard();
            LogTransaction("Withdraw " + amount.ToString("C") + " from " + selectedAccount.AccountTypeName + ": " + status);
        }

        private void btnCalculateInterest_Click(object sender, EventArgs e)
        {
            if (!EnsureAccountSelected()) return;

            decimal interest = selectedAccount.ApplyInterest();
            RefreshAccountCard();
            LogTransaction("Interest calculated on " + selectedAccount.AccountTypeName + ": " + interest.ToString("C") + " - " + selectedAccount.LastTransactionStatus);
        }

        private void btnManageCustomers_Click(object sender, EventArgs e)
        {
            // The Controller instance is passed in so MainForm and
            // ManageCustomersForm both operate on the exact same customer
            // records - there is still only ever one List<Customer> in the
            // whole application, and it lives inside the Controller.
            using (ManageCustomersForm manageForm = new ManageCustomersForm(customerController))
            {
                manageForm.ShowDialog(this);
            }

            PopulateCustomerList();
        }

        /// <summary>
        /// Sprint 3, Task 4: opens the Transfer Funds dialog for the currently
        /// selected customer, so money can be moved between two of their own
        /// accounts. The dialog itself never stores accounts or calls Withdraw/
        /// Deposit directly - it only calls CustomerController.TransferFunds().
        /// </summary>
        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if (currentCustomer == null)
            {
                MessageBox.Show(this, "Please select a customer first.", "No Customer Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (currentCustomer.Accounts.Count < 2)
            {
                MessageBox.Show(this, "This customer needs at least two accounts before a transfer can be made.",
                    "Not Enough Accounts", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string resultMessage;
            using (TransferForm transferForm = new TransferForm(customerController, currentCustomer))
            {
                transferForm.ShowDialog(this);
                resultMessage = transferForm.ResultMessage;
            }

            // Balances may have changed on either account, so refresh everything
            // for the currently selected account and log what happened.
            if (!string.IsNullOrEmpty(resultMessage))
            {
                LogTransaction(resultMessage);
            }
            RefreshAccountCard();
        }

        /// <summary>
        /// Sprint 3, Task 3: opens the Add New Account dialog for the currently
        /// selected customer, letting a new Everyday/Investment/Omni account be
        /// created at runtime and attached to their List&lt;Account&gt;.
        /// </summary>
        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            if (currentCustomer == null)
            {
                MessageBox.Show(this, "Please select a customer first.", "No Customer Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (AddAccountForm addAccountForm = new AddAccountForm(customerController, currentCustomer))
            {
                addAccountForm.ShowDialog(this);
            }

            // Refresh the account list for the same customer so the newly added
            // account shows up immediately.
            cmbCustomer_SelectedIndexChanged(this, EventArgs.Empty);
        }

        private bool EnsureAccountSelected()
        {
            if (selectedAccount == null)
            {
                MessageBox.Show(this, "Please select an account first.", "No Account Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private bool TryGetAmount(out decimal amount)
        {
            amount = 0m;

            if (!EnsureAccountSelected()) return false;

            bool isValidNumber = decimal.TryParse(txtAmount.Text, out amount);

            if (!isValidNumber || amount <= 0)
            {
                MessageBox.Show(this, "Please enter a valid amount greater than zero.", "Invalid Amount",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearAccountCard()
        {
            lblAccountTypeValue.Text = "Select an account";
            lblAccountNumberValue.Text = "Account Number: -";
            lblBalanceValue.Text = "$0.00";
            lblExtraInfoValue.Text = "";
            lblLastTransactionValue.Text = "No transactions yet.";
            lblLastTransactionValue.ForeColor = Color.DarkSlateGray;
        }

        private void RefreshAccountCard()
        {
            if (selectedAccount == null)
            {
                ClearAccountCard();
                return;
            }

            lblAccountTypeValue.Text = selectedAccount.AccountTypeName;
            lblAccountNumberValue.Text = "Account Number: " + selectedAccount.AccountNumber;
            lblBalanceValue.Text = selectedAccount.Balance.ToString("C");
            lblExtraInfoValue.Text = selectedAccount.GetExtraInfo();
            lblLastTransactionValue.Text = selectedAccount.LastTransactionStatus;

            bool transactionFailed = selectedAccount.LastTransactionStatus.Contains("Failed");
            if (transactionFailed)
            {
                lblLastTransactionValue.ForeColor = Color.Firebrick;
            }
            else
            {
                lblLastTransactionValue.ForeColor = Color.SeaGreen;
            }
        }

        private void LogTransaction(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            lstTransactionHistory.Items.Insert(0, "[" + timestamp + "] " + message);
        }
    }
}
