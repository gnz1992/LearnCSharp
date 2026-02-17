# Project 5: Simple Bank System

**Difficulty:** Intermediate+
**OOP Focus:** All 4 OOP pillars together, Exception handling, Object relationships, Enums

---

## The Story

Build a console-based banking system. Customers can have multiple accounts
(checking, savings, loan). They can deposit, withdraw, transfer, and view
their transaction history. The bank enforces rules like minimum balances,
withdrawal limits, and interest calculations.

This project deliberately combines ALL four OOP pillars:
- **Encapsulation**: protect balances, enforce rules through methods
- **Inheritance**: different account types share a base but behave differently
- **Interfaces**: `IInterestBearing`, `ITransferable`
- **Polymorphism**: treat all accounts uniformly via the base type

---

## Exceptions to create (custom exceptions)

Create these exception classes (they should inherit from `Exception`):

- `InsufficientFundsException` - thrown when withdrawal exceeds balance
- `AccountFrozenException` - thrown when any operation is attempted on a frozen account
- `DailyLimitExceededException` - thrown when a single-day withdrawal exceeds the limit
- `InvalidAmountException` - thrown for negative or zero amounts

---

## Interfaces to define

### `IInterestBearing`
- `double InterestRate { get; }` - annual interest rate (e.g. 0.05 = 5%)
- `void ApplyInterest()` - calculates and adds/charges interest to the balance

### `ITransferable`
- `void TransferTo(Account destination, decimal amount)` - move money to another account

---

## Class hierarchy

```
Account (abstract base)
├── CheckingAccount  (implements ITransferable)
├── SavingsAccount   (implements IInterestBearing, ITransferable)
└── LoanAccount      (implements IInterestBearing)
```

---

## Class specifications

### `Transaction` (simple record/class)
- Type (enum): `Deposit`, `Withdrawal`, `Transfer`, `InterestApplied`, `InterestCharged`
- Amount (decimal)
- Date (DateTime)
- Description (string)
- Running balance after this transaction (decimal)

### `Account` (abstract)
- Properties: AccountNumber (auto-generated, read-only), Balance (private set), IsActive, IsFrozen, Owner (Customer reference), DateOpened
- Abstract methods:
  - `Deposit(decimal amount)` - all accounts can receive money (but maybe with rules)
  - `Withdraw(decimal amount)` - rules differ per account type
- Virtual method: `PrintStatement()` - prints all transactions
- Every successful deposit/withdrawal records a `Transaction`
- `Freeze()` / `Unfreeze()` methods

### `CheckingAccount` (extends Account, ITransferable)
- Has a `DailyWithdrawalLimit` (e.g. 1000)
- Tracks how much has been withdrawn today (resets at midnight)
- `Withdraw` throws `DailyLimitExceededException` if the daily limit would be exceeded
- `TransferTo` deducts from this account and deposits to destination

### `SavingsAccount` (extends Account, IInterestBearing, ITransferable)
- Has a `MinimumBalance` (e.g. 100)
- `Withdraw` throws `InsufficientFundsException` if balance would drop below minimum
- `ApplyInterest()` adds monthly interest (InterestRate / 12 × balance) to the account
- Limits withdrawals to 6 per month (bank rule)

### `LoanAccount` (extends Account, IInterestBearing)
- Represents a debt: balance starts negative (what you owe)
- `Deposit` = making a loan payment (reduces what you owe)
- `Withdraw` = drawing more credit (increases what you owe), only up to a credit limit
- `ApplyInterest()` charges interest on the outstanding balance

### `Customer`
- Properties: FullName, DateOfBirth, CustomerID (auto-generated), a list of Accounts
- `OpenAccount(Account account)` - adds account to the customer
- `CloseAccount(string accountNumber)` - only if balance is 0 (or fully paid for loans)
- `GetTotalBalance()` - sum of all account balances
- `PrintSummary()` - shows customer info and all accounts with current balances

### `Bank`
- Has a name and a list of Customers
- `AddCustomer(Customer c)`
- `FindCustomer(string customerId)`
- `FindAccount(string accountNumber)` - searches across all customers
- `ProcessDailyInterest()` - calls `ApplyInterest()` on every `IInterestBearing` account
- `PrintAllAccounts()` - lists all accounts across all customers

---

## Example console output

```
=== First National Bank ===

Customer: Alice Smith (ID: CUS-0042)
  [CHK-1001] Checking Account | Balance: $1,250.00 | Active
  [SAV-2001] Savings Account  | Balance: $5,500.00 | Active
  Total: $6,750.00

Customer: Bob Jones (ID: CUS-0043)
  [CHK-1002] Checking Account | Balance: $300.00   | Active
  [LON-3001] Loan Account     | Balance: -$12,000  | Active (Credit limit: $15,000)
  Total: -$11,700.00

--- Transaction: Withdraw $2,000 from Alice's checking ---
Error: Daily withdrawal limit of $1,000 exceeded. (Attempted: $2,000)

--- Transfer $500 from Alice's checking to Bob's checking ---
Alice's checking: $750.00
Bob's checking:   $800.00

--- Applying monthly interest on all savings accounts ---
SAV-2001 interest applied: +$22.92 (0.05% monthly)
```

---

## Requirements & Constraints

- All monetary values use `decimal`, not `double` (important for precision in finance!)
- Custom exceptions must be thrown and caught - do not use generic `Exception` for business rules
- Account numbers must be unique and auto-generated (each type has its own prefix: CHK-, SAV-, LON-)
- Balance must be `private set` - never directly settable from outside

---

## Hints (not code - just direction)

- `decimal` arithmetic works the same as `double` but use `m` suffix for literals: `100.0m`
- Custom exceptions just need `class InsufficientFundsException : Exception` with constructors
- For daily withdrawal tracking in `CheckingAccount`, store the date of the last withdrawal and the total so far today. If the date changed, reset the counter.
- For the 6-per-month savings limit, store the month + count of withdrawals
- Use `try/catch` in `Program.cs` to handle the custom exceptions gracefully and print error messages
- `IInterestBearing` lets `Bank.ProcessDailyInterest()` work on all interest-bearing accounts without knowing their concrete types

---

## Bonus Challenges

1. **ATM simulation** - a console loop where the user types commands (`deposit`, `withdraw`, `balance`, `quit`) to interact with an account
2. **Transaction search** - filter transactions by date range or type
3. **Compound interest** - for `LoanAccount`, apply interest on previously charged interest
4. **Account locking** - after 3 failed (insufficient funds) withdrawals in a row, freeze the account
5. **Multi-currency** - add a `Currency` enum. Accounts have a currency. Transfers between different currencies apply an exchange rate.
