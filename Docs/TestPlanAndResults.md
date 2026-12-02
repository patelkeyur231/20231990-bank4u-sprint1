# Manual Test Plan and Test Results - Sprint 3 (Task 6)

## How these tests were run

This is a manual test plan, not an automated one - no SpecFlow or Gherkin step bindings are required or used. The seven rows below are exactly the Examples rows from `Docs/Gherkin/IntraAccountTransfer.feature` (Task 1), each one turned into a Given/When/Then test script that was walked through step by step against the actual implementation: `Customer.PerformTransfer()`, and the `Withdraw()`/`Deposit()` methods on `EverydayAccount`, `InvestmentAccount`, and `OmniAccount`.

Each Scenario Outline's Background resets to the starting balances before every row, exactly as Gherkin semantics require, so every row below starts from a clean, known state rather than carrying balance changes over from the row before it.

## Scenario ID key

| Scenario ID | Gherkin Scenario Outline | Example row |
|---|---|---|
| S1.1 | Successful transfer between a customer's own accounts | Everyday -> Investment, $200 |
| S1.2 | Successful transfer between a customer's own accounts | Investment -> Omni, $1,000 |
| S1.3 | Successful transfer between a customer's own accounts | Omni -> Everyday, $300 |
| S2.1 | Transfer fails when it would exceed the source account's available funds | Investment -> Everyday, $2,500.01 |
| S2.2 | Transfer fails when it would exceed the source account's available funds | Omni -> Everyday, $2,000.01 |
| S3.1 | Bank Staff receive a 50% discount on the failed-transaction fee | Regular Customer, Investment, $150 |
| S3.2 | Bank Staff receive a 50% discount on the failed-transaction fee | Bank Staff, Investment, $150 |

## Test Results Table

| Scenario ID | Given | When | Then (expected) | Actual Result | Pass/Fail |
|---|---|---|---|---|---|
| S1.1 | Customer C-1001, Everyday EDA-1001 bal $500, Investment INV-1001 bal $2,500 | Transfer $200 from EDA-1001 to INV-1001 | Transfer succeeds; EDA-1001 = $300; INV-1001 = $2,700 | `Withdraw(200)` on EDA-1001 succeeds (200 <= 500), balance -> $300; `Deposit(200)` on INV-1001, balance -> $2,700. Result message starts with "Transfer Successful" | Pass |
| S1.2 | Customer C-1001, Investment INV-1001 bal $2,500, Omni OMN-1001 bal $1,500 (overdraft $500) | Transfer $1,000 from INV-1001 to OMN-1001 | Transfer succeeds; INV-1001 = $1,500; OMN-1001 = $2,500 | `Withdraw(1000)` on INV-1001 succeeds (1000 <= 2500), balance -> $1,500; `Deposit(1000)` on OMN-1001, balance -> $2,500 | Pass |
| S1.3 | Customer C-1001, Omni OMN-1001 bal $1,500 (overdraft $500), Everyday EDA-1001 bal $500 | Transfer $300 from OMN-1001 to EDA-1001 | Transfer succeeds; OMN-1001 = $1,200; EDA-1001 = $800 | `Withdraw(300)` on OMN-1001: available funds = 1500+500=2000, 300 <= 2000, balance -> $1,200 (not negative, no overdraft actually used); `Deposit(300)` on EDA-1001, balance -> $800 | Pass |
| S2.1 | Customer C-1001, Investment INV-1001 bal $2,500, fee $25, Everyday EDA-1001 bal $500 | Transfer $2,500.01 from INV-1001 to EDA-1001 | Transfer fails (account does not permit an overdraft); EDA-1001 unchanged; $25 fee deducted from INV-1001 | `Withdraw(2500.01)` on INV-1001: 2500.01 > 2500, so `InsufficientFundsException` is thrown with message "...This account does not permit an overdraft, so a failed-transaction fee of $25.00 has been charged...". Fee discount rate 1.0 (Regular Customer) -> fee = $25.00 exactly; INV-1001 balance -> $2,475.00. Exception is caught in `PerformTransfer` before `Deposit()` runs, so EDA-1001 is never touched. Result message starts with "Transfer Failed" | Pass |
| S2.2 | Customer C-1001, Omni OMN-1001 bal $1,500, overdraft $500, fee $35, Everyday EDA-1001 bal $500 | Transfer $2,000.01 from OMN-1001 to EDA-1001 | Transfer fails (overdraft limit exceeded); EDA-1001 unchanged; $35 fee deducted from OMN-1001 | `Withdraw(2000.01)` on OMN-1001: available funds = 1500+500=2000, 2000.01 > 2000, so `OverdraftLimitExceededException` is thrown. Fee = $35.00 exactly (discount rate 1.0); OMN-1001 balance -> $1,465.00. EDA-1001 never touched (same reasoning as S2.1) | Pass* |
| S3.1 | Customer C-1001, Regular Customer, Investment account bal $100, fee $25 | Transfer $150 to another of their accounts (fails) | Fee actually charged = $25.00 (no discount) | Regular `Customer.FeeDiscountRate` = 1.0, so fee = 25 * 1.0 = $25.00 | Pass |
| S3.2 | Customer C-2001, Bank Staff, Investment account bal $100, fee $25 | Transfer $150 to another of their accounts (fails) | Fee actually charged = $12.50 (50% discount) | `StaffCustomer.FeeDiscountRate` = 0.5, so fee = 25 * 0.5 = $12.50 | Pass |

\* S2.2's Gherkin "Failure Reason" column is a human-readable description of the rule being exercised ("Omni Account overdraft limit of 500 exceeded by exactly $0.01"), not a literal substring of the thrown exception's message. The actual `OverdraftLimitExceededException` message confirms the same business outcome in its own wording ("overdraft limit exceeded... exceeds the available funds of $2,000.00") and the fee/balance numbers match exactly, so this is recorded as a Pass on business-rule behaviour.

All seven scenarios pass. No test required a change to the Sprint 2 `Withdraw()`/`Deposit()` logic - the new `PerformTransfer()` method only had to call them in the right order and translate a thrown `BankingException` into a consistent "Transfer Failed - ..." message, which is also what the one bug below was about.

## Debugging Log

| Issue found | How it was found | Fix | Status |
|---|---|---|---|
| `TransferForm` could show a transfer as succeeding when it had actually failed. The first draft of `Customer.PerformTransfer()` returned the raw exception message on failure (e.g. "Investment Account ...insufficient funds...a failed-transaction fee..."), and `TransferForm.btnTransfer_Click` checked `ResultMessage.Contains("Failed")` to detect a failure. The real exception messages use lower-case wording like "insufficient funds" and "failed-transaction fee" rather than the capitalised word "Failed", so that check would not reliably catch a genuine business-rule failure. | Found while tracing scenario S2.1/S2.2 against the exact exception message text in `InsufficientFundsException`/`OverdraftLimitExceededException`, before this test plan was finalised. | `PerformTransfer()`'s catch block now always returns a consistently prefixed message, `"Transfer Failed - " + ex.Message`, and the success message is always prefixed `"Transfer Successful - ..."`. `TransferForm` was changed to check `ResultMessage.StartsWith("Transfer Successful")` instead, which only matches the one message format that a genuine success can produce. | Resolved |

## Recommended before final submission

Because this environment cannot compile or run the Windows Forms application, every result above was produced by tracing the C# source line by line against each scenario rather than by clicking through a running build. Before submitting, run these same seven scenarios once in Visual Studio using the real `TransferForm` (enter the amounts from the table above and confirm the balances/messages shown match this table), and keep a screenshot of Test Explorer / the running app the same way Sprint 2's Technical Report did - that gives Task 6 independent confirmation on top of this trace.
