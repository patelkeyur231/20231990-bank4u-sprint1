using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using BankSprint1.Models;

namespace BankSprint1.Controllers
{
    /// <summary>
    /// Controller layer for the MVC pattern, extended across Sprint 2 and Sprint 3.
    /// This class is the only place in the whole application that owns the master
    /// List&lt;Customer&gt; - no Form is allowed to hold that list itself. Every
    /// Create, Read, Update, and Delete action on customer records goes through
    /// one of the methods below, so a Windows Forms view (or any other UI built
    /// later) only ever talks to this Controller and never touches the
    /// underlying collection directly. Sprint 3 adds dynamic account creation,
    /// intra-account transfers, and saving/loading the whole customer list as
    /// JSON, but the same rule still applies - the Form never does this work
    /// itself, it only ever calls a method on this Controller.
    /// </summary>
    public class CustomerController
    {
        private readonly List<Customer> customers;

        public CustomerController()
        {
            customers = new List<Customer>();
        }

        /// <summary>
        /// CREATE: builds a new Customer (or StaffCustomer, when isStaff is true)
        /// and adds it to the managed collection. Rejects the request if the
        /// customer number is already in use.
        /// </summary>
        /// <param name="customerNumber">Unique customer number, e.g. "C-1001".</param>
        /// <param name="name">Full name of the customer.</param>
        /// <param name="contactDetails">Email or phone contact for the customer.</param>
        /// <param name="isStaff">True to create a StaffCustomer (50% fee discount).</param>
        /// <returns>The newly created Customer, or null if the customer number was already taken.</returns>
        public Customer CreateCustomer(string customerNumber, string name, string contactDetails, bool isStaff)
        {
            if (GetCustomerByNumber(customerNumber) != null)
            {
                return null;
            }

            Customer newCustomer;
            if (isStaff)
            {
                newCustomer = new StaffCustomer(customerNumber, name, contactDetails);
            }
            else
            {
                newCustomer = new Customer(customerNumber, name, contactDetails);
            }

            customers.Add(newCustomer);
            return newCustomer;
        }

        /// <summary>
        /// READ: returns every managed customer. A new List is returned each time
        /// (a copy, not the live internal list) so a View cannot add or remove
        /// customers just by editing what this method hands back - any change
        /// still has to go through CreateCustomer/UpdateCustomerDetails/DeleteCustomer.
        /// </summary>
        /// <returns>A new List&lt;Customer&gt; containing every customer currently managed.</returns>
        public List<Customer> GetAllCustomers()
        {
            return new List<Customer>(customers);
        }

        /// <summary>
        /// READ: finds a single customer by their unique customer number.
        /// </summary>
        /// <param name="customerNumber">The customer number to search for.</param>
        /// <returns>The matching Customer, or null if no customer has that number.</returns>
        public Customer GetCustomerByNumber(string customerNumber)
        {
            foreach (Customer customer in customers)
            {
                if (customer.CustomerNumber == customerNumber)
                {
                    return customer;
                }
            }
            return null;
        }

        /// <summary>
        /// READ: finds a customer by their position in the managed list. Used by
        /// Views that display customers in a ListBox/ComboBox and need to map a
        /// SelectedIndex back to the Customer it represents, without ever storing
        /// the list themselves.
        /// </summary>
        /// <param name="index">Zero-based position, matching the order returned by GetAllCustomers().</param>
        /// <returns>The Customer at that position, or null if the index is out of range.</returns>
        public Customer GetCustomerByIndex(int index)
        {
            if (index < 0 || index >= customers.Count)
            {
                return null;
            }
            return customers[index];
        }

        /// <summary>
        /// READ: the number of customers currently managed.
        /// </summary>
        /// <returns>The total customer count.</returns>
        public int GetCustomerCount()
        {
            return customers.Count;
        }

        /// <summary>
        /// UPDATE: changes the name and contact details of an existing customer.
        /// The customer number itself is treated as a fixed identifier and cannot
        /// be changed through this method.
        /// </summary>
        /// <param name="customerNumber">Customer number identifying which record to update.</param>
        /// <param name="newName">The replacement name.</param>
        /// <param name="newContactDetails">The replacement contact details.</param>
        /// <returns>True if a matching customer was found and updated; false otherwise.</returns>
        public bool UpdateCustomerDetails(string customerNumber, string newName, string newContactDetails)
        {
            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                return false;
            }

            customer.Name = newName;
            customer.ContactDetails = newContactDetails;
            return true;
        }

        /// <summary>
        /// DELETE: removes a customer from the managed collection entirely,
        /// including all of their accounts.
        /// </summary>
        /// <param name="customerNumber">Customer number identifying which record to remove.</param>
        /// <returns>True if a matching customer was found and removed; false otherwise.</returns>
        public bool DeleteCustomer(string customerNumber)
        {
            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                return false;
            }

            customers.Remove(customer);
            return true;
        }

        /// <summary>
        /// Adds an already-constructed Account to an existing customer. Kept on
        /// the Controller (rather than letting a Form call customer.AddAccount()
        /// directly) so every write to customer data - accounts included - goes
        /// through this one layer.
        /// </summary>
        /// <param name="customerNumber">Customer number identifying who the account belongs to.</param>
        /// <param name="account">The Account to attach to that customer.</param>
        /// <returns>True if a matching customer was found and the account was attached; false otherwise.</returns>
        public bool AddAccountToCustomer(string customerNumber, Account account)
        {
            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                return false;
            }

            customer.AddAccount(account);
            return true;
        }

        /// <summary>
        /// Sprint 3, Task 3: dynamically creates a brand new Account of the
        /// requested type and attaches it to an existing customer at runtime -
        /// this is what lets the GUI's "Add New Account" feature grow a
        /// customer's List&lt;Account&gt; (the One-to-Many relationship between
        /// Customer and Account) without the Form ever constructing an Account
        /// object itself. The account number is generated here so every account
        /// in the system gets a unique, predictable number.
        /// </summary>
        /// <param name="customerNumber">Customer number the new account will belong to.</param>
        /// <param name="accountType">One of "Everyday", "Investment", or "Omni".</param>
        /// <param name="openingBalance">Starting balance for the new account.</param>
        /// <param name="interestRate">Interest rate - used by Investment and Omni accounts only.</param>
        /// <param name="overdraftLimit">Overdraft limit - used by Omni accounts only.</param>
        /// <param name="failedTransactionFee">Failed-transaction fee - used by Investment and Omni accounts only.</param>
        /// <returns>The newly created Account, or null if the customer was not found or accountType was not recognised.</returns>
        public Account AddNewAccount(string customerNumber, string accountType, decimal openingBalance,
            decimal interestRate, decimal overdraftLimit, decimal failedTransactionFee)
        {
            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                return null;
            }

            string accountNumber = GenerateAccountNumber(accountType, customer.CustomerNumber, customer.Accounts.Count);

            Account newAccount;
            if (accountType == "Everyday")
            {
                newAccount = new EverydayAccount(accountNumber, openingBalance);
            }
            else if (accountType == "Investment")
            {
                newAccount = new InvestmentAccount(accountNumber, openingBalance, interestRate, failedTransactionFee);
            }
            else if (accountType == "Omni")
            {
                newAccount = new OmniAccount(accountNumber, openingBalance, interestRate, overdraftLimit, failedTransactionFee);
            }
            else
            {
                return null;
            }

            customer.AddAccount(newAccount);
            return newAccount;
        }

        /// <summary>
        /// Builds a short, readable, unique-enough account number from the account
        /// type and the customer's own account count, e.g. "EDA-C-1001-2" for the
        /// second account opened by customer C-1001.
        /// </summary>
        private string GenerateAccountNumber(string accountType, string customerNumber, int existingAccountCount)
        {
            string prefix;
            if (accountType == "Everyday")
            {
                prefix = "EDA";
            }
            else if (accountType == "Investment")
            {
                prefix = "INV";
            }
            else
            {
                prefix = "OMN";
            }

            return prefix + "-" + customerNumber + "-" + (existingAccountCount + 1);
        }

        /// <summary>
        /// Sprint 3, Task 1/3: moves funds between two accounts belonging to the
        /// SAME customer (transfers between different customers are out of scope
        /// for this sprint). Looks the customer up, then delegates the actual
        /// transfer to Customer.PerformTransfer(), which reuses the existing
        /// Withdraw()/Deposit() business rules - so an Omni Account's overdraft
        /// limit, an Investment Account's failed-transaction fee, and the Bank
        /// Staff 50% fee discount are all still enforced correctly during a
        /// transfer, exactly as they are for an ordinary withdrawal.
        /// </summary>
        /// <param name="customerNumber">Customer number who owns both accounts.</param>
        /// <param name="sourceAccount">The account to withdraw from.</param>
        /// <param name="destinationAccount">The account to deposit into.</param>
        /// <param name="amount">The amount to transfer.</param>
        /// <returns>A user-friendly status message describing whether the transfer succeeded or why it failed.</returns>
        public string TransferFunds(string customerNumber, Account sourceAccount, Account destinationAccount, decimal amount)
        {
            Customer customer = GetCustomerByNumber(customerNumber);
            if (customer == null)
            {
                return "Transfer Failed - Customer not found.";
            }

            return customer.PerformTransfer(sourceAccount, destinationAccount, amount);
        }

        /// <summary>
        /// Sprint 3, Task 5: saves every managed customer (and all of their
        /// accounts) to a local JSON file using System.Text.Json. The Account and
        /// Customer classes are marked with [JsonDerivedType] attributes so that
        /// polymorphic types - an EverydayAccount vs an InvestmentAccount, or a
        /// regular Customer vs a StaffCustomer - are written with enough
        /// information to be rebuilt correctly when loaded back again.
        /// </summary>
        /// <param name="filePath">Full path of the JSON file to write.</param>
        public void SaveToFile(string filePath)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(customers, options);
            File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// Sprint 3, Task 5: loads customers (and their accounts) back from a
        /// previously saved JSON file, replacing whatever this Controller
        /// currently holds. If the file does not exist yet (e.g. the very first
        /// time the application is ever run), this method does nothing and the
        /// Controller is left empty, so the calling Form can fall back to seeding
        /// demo data instead.
        /// </summary>
        /// <param name="filePath">Full path of the JSON file to read.</param>
        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            string json = File.ReadAllText(filePath);
            List<Customer> loadedCustomers = JsonSerializer.Deserialize<List<Customer>>(json);

            customers.Clear();
            if (loadedCustomers != null)
            {
                customers.AddRange(loadedCustomers);
            }
        }
    }
}
