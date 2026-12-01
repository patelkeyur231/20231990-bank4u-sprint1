Feature: Intra-Account Fund Transfer
  As a bank customer
  I want to transfer funds between my own accounts
  So that I can manage my money without needing to visit a branch

  These scenarios cover only the NEW Sprint 3 behaviour (transferring between
  a customer's own accounts, and how the Bank Staff fee discount applies to a
  failed transfer). Plain Deposit/Withdraw rules, and basic input validation
  such as a zero or negative amount, are already covered by the Sprint 2
  MSTest suite and are not repeated here.

  Background:
    Given customer "C-1001" is a Regular Customer with the following accounts:
      | Account Type | Account Number | Balance | Overdraft Limit | Failed Transaction Fee |
      | Everyday     | EDA-1001       | 500     | 0                | 0                      |
      | Investment   | INV-1001       | 2500    | 0                | 25                     |
      | Omni         | OMN-1001       | 1500    | 500              | 35                     |

  Scenario Outline: Successful transfer between a customer's own accounts
    When customer "C-1001" transfers <Amount> from "<Source Account>" to "<Destination Account>"
    Then the transfer should succeed
    And the balance of "<Source Account>" should be <Source Balance After>
    And the balance of "<Destination Account>" should be <Destination Balance After>

    Examples:
      | Source Account | Destination Account | Amount | Source Balance After | Destination Balance After |
      | EDA-1001        | INV-1001             | 200    | 300                   | 2700                      |
      | INV-1001        | OMN-1001             | 1000   | 1500                  | 2500                      |
      | OMN-1001         | EDA-1001            | 300    | 1200                  | 800                       |

  Scenario Outline: Transfer fails when it would exceed the source account's available funds
    When customer "C-1001" transfers <Amount> from "<Source Account>" to "<Destination Account>"
    Then the transfer should fail with the reason "<Failure Reason>"
    And the balance of "<Destination Account>" should be unchanged
    And a failed-transaction fee of <Fee Charged> should be deducted from "<Source Account>"

    Examples:
      | Source Account | Destination Account | Amount  | Failure Reason                                              | Fee Charged |
      | INV-1001        | EDA-1001            | 2500.01 | Investment Account does not permit an overdraft              | 25          |
      | OMN-1001         | EDA-1001            | 2000.01 | Omni Account overdraft limit of 500 exceeded by exactly $0.01 | 35          |

  Scenario Outline: Bank Staff receive a 50% discount on the failed-transaction fee during a failed transfer
    Given customer "<Customer Number>" is a <Role> with an Investment account "<Account Number>" holding a balance of <Balance> and a failed-transaction fee of <Standard Fee>
    When customer "<Customer Number>" transfers <Amount> from "<Account Number>" to one of their other accounts and the transfer fails
    Then a failed-transaction fee of <Fee Actually Charged> should be deducted from "<Account Number>"

    Examples:
      | Customer Number | Role    | Account Number | Balance | Standard Fee | Amount | Fee Actually Charged |
      | C-1001          | Regular Customer | INV-1001 | 100     | 25           | 150    | 25                    |
      | C-2001          | Bank Staff        | INV-2001 | 100     | 25           | 150    | 12.50                 |
