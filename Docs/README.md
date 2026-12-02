# Bank4U — Sprint 3 (IT7742 Assessment 3)

Student ID: 20231990
Student: Keyur
Solution: `20231990_Keyur_BankSprint1`

## What this is

A continuous banking-system prototype, now in its third and final sprint.
Sprint 1 built the domain model (Customer/StaffCustomer and an Everyday/
Investment/Omni Account hierarchy) and a Windows Forms GUI ("Bank4U") to
exercise it. Sprint 2 added an MVC Controller layer, customer management
Forms, and a custom exception hierarchy. Sprint 3 (this sprint) adds:

- **Intra-account transfers**: a new branded **Transfer Between Accounts**
  dialog lets a customer move funds between two of their own accounts. It
  reuses the existing `Withdraw()`/`Deposit()` business rules, so overdraft
  limits, failed-transaction fees, and the Bank Staff 50% discount all still
  apply exactly as they do for an ordinary withdrawal.
- **Dynamic account creation**: a new **Add New Account** dialog lets a
  customer be given a brand new Everyday/Investment/Omni account at
  runtime, growing their account list beyond what was seeded at start-up.
- **JSON persistence**: the entire customer/account list is saved to a
  local `bank_data.json` file automatically when the application closes,
  and loaded back automatically when it next opens, using
  `System.Text.Json` with `[JsonDerivedType]`/`[JsonConstructor]`
  attributes so polymorphic types (which concrete Account subclass, Regular
  Customer vs Bank Staff) are rebuilt correctly.
- **Visual/Form Inheritance**: every Form now inherits from a shared
  `BaseForm`, which builds the common navy header bar once instead of each
  Form duplicating that code.
- An **MVC Controller layer** (`CustomerController`) that owns every
  customer record. No Form stores a `List<Customer>` directly — every
  Create/Read/Update/Delete action on a customer, every new account, and
  every save/load goes through the Controller.
- Two branded Windows Forms for customer management: **Manage Customers**
  (lists every customer, with Add/Edit/Delete) and a shared **Add/Edit
  Customer** dialog.
- A **custom exception hierarchy** (`BankingException`,
  `InsufficientFundsException`, `OverdraftLimitExceededException`) thrown
  when a withdrawal (or transfer) exceeds an account's available funds or
  overdraft limit, with a message specific to the account type. A $0 or
  negative amount is still handled as a plain validation failure, not an
  exception.
- An **MSTest unit test suite** (`BankSprint1.Tests`) covering Deposit,
  Withdraw, Interest and Fee logic across all three account types,
  including the required edge cases (exact-balance withdrawal, $0
  withdrawal, and an Omni Account overdraft exceeded by exactly $0.01).
  Sprint 3's new behaviour (transfers, Bank Staff discount on a failed
  transfer) is covered by the manual test plan in `Docs/TestPlanAndResults.md`
  instead, traced against the Gherkin scenarios in `Docs/Gherkin/`.

## How to open and run

1. Install **Visual Studio 2022** (Community edition is free) with the
   **.NET desktop development** workload ticked during install.
2. Double-click `20231990_Keyur_BankSprint1.sln` to open the solution.
3. Set **BankSprint1** as the startup project (right-click it in Solution
   Explorer → *Set as Startup Project*) if it isn't already.
4. Press **F5** (or the green ▶ Start button) to build and run the GUI.
5. In the app: pick a customer from the dropdown (top-left), pick an
   account type from the list below it, enter an amount, and use Deposit /
   Withdraw / Calculate Interest. Watch the balance, feedback message, and
   transaction history update. Click **Manage Customers** in the sidebar to
   add, edit, or delete customer records. Click **Transfer Between
   Accounts** to move funds between two of the selected customer's own
   accounts, or **Add New Account** to give them a brand new account.
6. Closing the application automatically saves everything to
   `bank_data.json` next to the .exe; reopening it loads that same data
   back in, so any transfers, new accounts, or customer edits are still
   there. Delete `bank_data.json` (or run from a fresh `bin` folder) to
   reset back to the original demo data.

No NuGet packages are required for the main app — it targets
`net8.0-windows` using only the built-in Windows Forms libraries. If Visual
Studio prompts to install a missing .NET 8 SDK, accept it (or install from
https://dotnet.microsoft.com).

## Running the Unit Tests

The `BankSprint1.Tests` project uses **MSTest** and lives alongside
`BankSprint1` in this same solution.

1. Open the **Test Explorer** window: Visual Studio menu → **Test** →
   **Test Explorer** (or `Ctrl+E, T`).
2. Build the solution once (**Build** → **Build Solution**, or `Ctrl+Shift+B`)
   so Test Explorer can discover the tests.
3. Click **Run All Tests** at the top of the Test Explorer panel (or the
   play icon). Every test should finish with a green tick.
4. Tests are grouped by class — `EverydayAccountTests`,
   `InvestmentAccountTests`, `OmniAccountTests`, `CustomerTests`, and
   `CustomerControllerTests` — matching the Models/Controllers they cover.

The first time Test Explorer runs, NuGet needs to restore the
`Microsoft.NET.Test.Sdk`, `MSTest.TestFramework`, and `MSTest.TestAdapter`
packages for the test project; this happens automatically on build as long
as Visual Studio has internet access.

## Project structure

```
20231990_Keyur_BankSprint1.sln
BankSprint1/
  BankSprint1.csproj
  Program.cs                     entry point
  Assets/logo.png                 Bank4U logo used in the header
  Models/
    Person.cs                     abstract base (Name, ContactDetails)
    Customer.cs                   Regular customer (Model): CustomerNumber + Accounts, PerformTransfer()
    StaffCustomer.cs               Bank staff: overrides the 50% fee discount
    Account.cs                     abstract base (Balance, Deposit, abstract Withdraw/CalculateInterest)
    EverydayAccount.cs             no interest, no overdraft, no fees
    InvestmentAccount.cs           variable interest, fixed fee on failed withdrawal
    OmniAccount.cs                  interest over $1,000, overdraft, fixed fee if overdraft exceeded
  Controllers/
    CustomerController.cs          owns List<Customer>; CRUD, AddNewAccount, TransferFunds, SaveToFile/LoadFromFile
  Exceptions/
    BankingException.cs            base exception for any banking business-rule failure
    InsufficientFundsException.cs  Everyday/Investment: withdrawal exceeds balance
    OverdraftLimitExceededException.cs  Omni: withdrawal exceeds balance + overdraft limit
  Forms/
    BaseForm.cs                     Sprint 3: shared base class (Visual/Form Inheritance) for every Form
    MainForm.cs / .Designer.cs      main banking screen (event handlers only - no banking calculations)
    ManageCustomersForm.cs / .Designer.cs   list customers, Add/Edit/Delete
    CustomerForm.cs / .Designer.cs           branded Add/Edit Customer dialog
    TransferForm.cs / .Designer.cs           Sprint 3: transfer funds between a customer's own accounts
    AddAccountForm.cs / .Designer.cs         Sprint 3: create a new account for a customer at runtime
BankSprint1.Tests/
  BankSprint1.Tests.csproj         MSTest project, references BankSprint1
  EverydayAccountTests.cs
  InvestmentAccountTests.cs
  OmniAccountTests.cs
  CustomerTests.cs
  CustomerControllerTests.cs
Docs/
  Bank4U_Sprint3_PlanningDocument.docx   Tasks 1-5: Gherkin, UML, Class Extensions Report, wireframes, sequence diagram
  TestPlanAndResults.md                  Task 6: manual test plan and test results table
  CustomerController_Documentation.docx  Task 7: generated from CustomerController's XML doc comments
  Bank4U_UserGuide_20231990_Keyur.docx   Task 8: 3-page User Guide for Bank Staff
  Gherkin/IntraAccountTransfer.feature  Task 1: Gherkin scenarios (also embedded in the Planning Document)
  screenshots/                          real screenshots from a running build, referenced by the User Guide
```

## Naming conventions used

- Solution: `[StudentID]_[StudentName]_[ProjectName]`
- Classes: PascalCase (e.g. `CustomerController`)
- Methods: PascalCase verbs (e.g. `CreateCustomer`)
- Variables: camelCase (e.g. `currentBalance`)

## GitHub

Repository: https://github.com/patelkeyur231/20231990-bank4u-sprint1

The Sprint 1 and Sprint 2 commit history stays in place; Sprint 3 work was
built on a `feature/sprint3-integration` branch and merged into `main`
through a Pull Request, so the staged, feature-by-feature history required
by this sprint is preserved in the commit log.

## Testing performed

Automated (see `BankSprint1.Tests`), covering Sprint 1/2 behaviour that did
not change in Sprint 3:

- Deposit, Withdraw, Interest, and Fee logic verified for all three account
  types, including inherited `Account` behaviour exercised through each
  concrete subclass.
- Edge cases: withdrawing the exact balance, withdrawing $0, and an Omni
  Account overdraft exceeded by exactly $0.01.
- `CustomerController` CRUD operations (create, read, update, delete),
  including duplicate-customer-number and unknown-customer-number cases.

Manual (see `Docs/TestPlanAndResults.md` for the full Sprint 3 Test Results
Table, traced against `Docs/Gherkin/IntraAccountTransfer.feature`):

- Added, edited, and deleted customers through the Manage Customers /
  Add/Edit Customer forms, confirming the main screen's dropdown refreshes
  immediately afterwards.
- Triggered an insufficient-funds withdrawal on an Everyday and an
  Investment account, and an overdraft-exceeded withdrawal on an Omni
  Account, confirming each shows an account-specific, user-friendly message
  rather than crashing.
- Compared a failed withdrawal fee on a regular customer's account against
  a staff customer's account, confirming the staff customer's fee is
  exactly 50% of the regular customer's fee.
- Transferred funds between a customer's own accounts, both successfully
  and in a way that exceeds available funds/overdraft, confirming balances
  update correctly and a failed transfer never moves half the money.
