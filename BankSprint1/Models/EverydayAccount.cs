using System.Text.Json.Serialization;
using BankSprint1.Exceptions;

namespace BankSprint1.Models
{
    /// <summary>
    /// Everyday Account: no interest, no overdraft, no transaction fees.
    /// The simplest account type - a failed withdrawal just fails, with no fee.
    /// </summary>
    public class EverydayAccount : Account
    {
        public override string AccountTypeName
        {
            get { return "Everyday Account"; }
        }

        public EverydayAccount(string accountNumber, decimal openingBalance)
            : base(accountNumber, openingBalance)
        {
        }

        /// <summary>
        /// Sprint 3: used only by System.Text.Json when loading this account back
        /// from the saved JSON file, so its exact saved balance and last
        /// transaction status are restored instead of starting fresh.
        /// </summary>
        [JsonConstructor]
        public EverydayAccount(string accountNumber, decimal balance, string lastTransactionStatus)
            : base(accountNumber, balance, lastTransactionStatus)
        {
        }

        public override void Withdraw(decimal amount, decimal feeDiscountRate)
        {
            if (amount <= 0)
            {
                LastTransactionStatus = "Withdrawal Failed - Amount must be greater than zero";
                return;
            }

            if (amount <= balance)
            {
                balance -= amount;
                LastTransactionStatus = $"Withdrawal Successful - {amount:C} withdrawn";
            }
            else
            {
                // No overdraft and no fee for this account type - it simply fails.
                // Sprint 2: this is now a business-rule failure, so it is raised as
                // a custom exception rather than just recorded in LastTransactionStatus.
                string message = $"Everyday Account {AccountNumber}: insufficient funds. " +
                    $"This account has no overdraft facility, so you cannot withdraw more than the current balance of {balance:C}.";
                LastTransactionStatus = "Withdrawal Failed - Insufficient Funds";
                throw new InsufficientFundsException(message);
            }
        }

        public override decimal CalculateInterest()
        {
            // Everyday accounts never earn interest.
            return 0m;
        }

        public override string GetExtraInfo()
        {
            return "Interest Rate: None\nOverdraft: Not permitted\nTransaction Fees: None";
        }
    }
}
