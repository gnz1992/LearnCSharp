// ============================================================
// TOPIC: Encapsulation
// Encapsulation = hiding internal data & controlling access
// through properties and access modifiers.
//
// Access Modifiers:
//   public    - accessible from anywhere
//   private   - accessible only inside this class
//   protected - accessible inside this class and subclasses
//   internal  - accessible within the same assembly
// ============================================================

namespace LearnCSharp.OOP.Encapsulation;

/// <summary>
/// BankAccount demonstrates encapsulation:
/// - The balance is private (hidden from outside)
/// - Public methods/properties control how it is accessed/changed
/// </summary>
public class BankAccount
{
    // Private field: cannot be read or changed directly from outside
    private decimal _balance;
    private readonly string _accountNumber;
    private readonly List<string> _transactionHistory;

    // Auto-property: shorthand for a private field + getter/setter
    public string OwnerName { get; private set; }

    // Read-only property: outside code can read, but not set
    public decimal Balance => _balance;

    public string AccountNumber => _accountNumber;

    public BankAccount(string ownerName, decimal initialDeposit = 0)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
            throw new ArgumentException("Owner name cannot be empty.");

        OwnerName = ownerName;
        _balance = initialDeposit;
        _accountNumber = GenerateAccountNumber();
        _transactionHistory = new List<string>();

        if (initialDeposit > 0)
            _transactionHistory.Add($"Initial deposit: +{initialDeposit:C}");
    }

    // Public method: the only way to add money
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive.");

        _balance += amount;
        _transactionHistory.Add($"Deposit: +{amount:C} | Balance: {_balance:C}");
        Console.WriteLine($"Deposited {amount:C}. New balance: {_balance:C}");
    }

    // Public method: the only way to remove money (with validation)
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive.");

        if (amount > _balance)
        {
            Console.WriteLine($"Insufficient funds. Balance: {_balance:C}, Requested: {amount:C}");
            return false;
        }

        _balance -= amount;
        _transactionHistory.Add($"Withdrawal: -{amount:C} | Balance: {_balance:C}");
        Console.WriteLine($"Withdrew {amount:C}. New balance: {_balance:C}");
        return true;
    }

    public void PrintHistory()
    {
        Console.WriteLine($"\nTransaction history for {OwnerName} ({_accountNumber}):");
        foreach (var entry in _transactionHistory)
            Console.WriteLine($"  {entry}");
    }

    // Private helper: not visible to outside code
    private static string GenerateAccountNumber()
    {
        return $"ACC-{Random.Shared.Next(10000, 99999)}";
    }

    public override string ToString() => $"[{_accountNumber}] {OwnerName}: {_balance:C}";
}
