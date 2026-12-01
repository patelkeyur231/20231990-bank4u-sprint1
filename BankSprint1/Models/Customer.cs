using System.Collections.Generic;
using System.Text.Json.Serialization;
using BankSprint1.Exceptions;

namespace BankSprint1.Models
{
    /// <summary>
    /// A Regular Customer of the bank. Holds a Customer Number and a collection of
    /// Accounts (Composition: a Customer "has" Accounts, and the Accounts cannot
    /// meaningfully exist in this prototype without an owning Customer).
    /// Sprint 3: the [JsonDerivedType] attributes tell System.Text.Json whether a
    /// saved customer should come back as a plain Customer or a StaffCustomer -
    /// without this, every customer loaded from the JSON file would come back as
    /// a Regular Customer, silently losing the Bank Staff fee discount.
    /// </summary>
    [JsonDerivedType(typeof(Customer), typeDiscriminator: "customer")]
    [JsonDerivedType(typeof(StaffCustomer), typeDiscriminator: "staff")]
    public class Customer : Person
    {
        private readonly string customerNumber;
        private readonly List<Account> accounts;

        public string CustomerNumber
        {
            get { return customerNumber; }
        }

        public List<Account> Accounts
        {
            get { return accounts; }
        }

        public Customer(string customerNumber, string name, string contactDetails)
            : base(name, contactDetails)
        {
            this.customerNumber = customerNumber;
            this.accounts = new List<Account>();
        }

        /// <summary>
        /// Regular customers pay the full fee. Bank Staff (see StaffCustomer) override
        /// this to apply the 50% discount business rule. Kept virtual so the discount
        /// lives entirely in the domain model, never in the GUI.
        /// </summary>
        public virtual decimal FeeDiscountRate
        {
            get { return 1.0m; }
        }

        /// <summary>
        /// Regular customers are labelled "Regular Customer". Bank Staff (see
        /// StaffCustomer) override this one property to change the label - the
        /// rest of GetProfileSummary() below never needs to change.
        /// </summary>
        public virtual string RoleLabel
        {
            get { return "Regular Customer"; }
        }

        public void AddAccount(Account account)
        {
            accounts.Add(account);
        }

        /// <summary>
        /// Deposits into the given account. All calculation happens inside Account;
        /// this method only routes the request and reports the result.
        /// </summary>
        public string PerformDeposit(Account account, decimal amount)
        {
            account.Deposit(amount);
            return account.LastTransactionStatus;
        }

        /// <summary>
        /// Withdraws from the given account, passing this customer's fee discount
        /// rate down into the Account so any failed-transaction fee is calculated
        /// with the correct staff/regular discount applied.
        /// Sprint 2: Account.Withdraw now throws a BankingException for any
        /// funds/overdraft business-rule failure. It is caught here so the rest of
        /// the application (the GUI included) keeps working with a simple returned
        /// status string, exactly as it did in Sprint 1 - only this class needs to
        /// know that an exception was involved.
        /// </summary>
        public string PerformWithdrawal(Account account, decimal amount)
        {
            try
            {
                account.Withdraw(amount, FeeDiscountRate);
                return account.LastTransactionStatus;
            }
            catch (BankingException ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// Sprint 3: moves funds from one of this customer's accounts to another
        /// of their own accounts (intra-account transfer only - transfers between
        /// different customers are out of scope). This reuses the exact same
        /// Withdraw()/Deposit() business rules as a normal transaction, so an
        /// Omni Account's overdraft limit, an Investment Account's failed-fee, and
        /// the Bank Staff 50% fee discount are all still applied correctly - the
        /// only new behaviour is that a successful withdrawal is immediately
        /// followed by a deposit into the destination account.
        /// </summary>
        /// <param name="sourceAccount">The account to withdraw from.</param>
        /// <param name="destinationAccount">The account to deposit into.</param>
        /// <param name="amount">The amount to move.</param>
        /// <returns>A user-friendly status message describing whether the transfer succeeded or why it failed.</returns>
        public string PerformTransfer(Account sourceAccount, Account destinationAccount, decimal amount)
        {
            if (sourceAccount == destinationAccount)
            {
                return "Transfer Failed - Source and destination accounts must be different.";
            }

            if (!accounts.Contains(sourceAccount) || !accounts.Contains(destinationAccount))
            {
                return "Transfer Failed - Both accounts must belong to this customer.";
            }

            try
            {
                // Withdraw first: if this throws, the destination account is never
                // touched, so the transfer either moves the full amount or nothing.
                sourceAccount.Withdraw(amount, FeeDiscountRate);
                destinationAccount.Deposit(amount);
                return $"Transfer Successful - {amount:C} moved from {sourceAccount.AccountTypeName} ({sourceAccount.AccountNumber}) " +
                    $"to {destinationAccount.AccountTypeName} ({destinationAccount.AccountNumber}).";
            }
            catch (BankingException ex)
            {
                // Prefixed with "Transfer Failed" (matching the two validation
                // messages above) so the caller can reliably tell a failed
                // transfer apart from a successful one just by checking how the
                // message starts, without needing to inspect anything else.
                return "Transfer Failed - " + ex.Message;
            }
        }

        public override string GetProfileSummary()
        {
            string summary = $"Customer No: {CustomerNumber}\n";
            summary += $"Name: {Name}\n";
            summary += $"Contact: {ContactDetails}\n";
            summary += $"Role: {RoleLabel}\n";
            summary += $"Accounts held: {accounts.Count}";
            return summary;
        }
    }
}
