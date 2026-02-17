namespace LearnCSharp.OOP.Encapsulation;

public static class EncapsulationDemo
{
    public static void Run()
    {
        // --- BankAccount: private field protected by public methods ---
        Console.WriteLine(">> BankAccount (private balance):");
        var account = new BankAccount("Alice", 1000m);

        // account._balance = 9999; // ERROR: private field
        account.Deposit(500m);
        account.Withdraw(200m);
        account.Withdraw(2000m); // fails gracefully

        Console.WriteLine(account);
        account.PrintHistory();

        // --- Temperature: property with validation ---
        Console.WriteLine("\n>> Temperature (property validation):");
        var temp = new Temperature(100); // boiling point
        Console.WriteLine($"Boiling point: {temp}");

        temp.Fahrenheit = 32; // freezing point set via Fahrenheit property
        Console.WriteLine($"Freezing point: {temp}");

        temp.Kelvin = 0; // absolute zero
        Console.WriteLine($"Absolute zero: {temp}");

        try
        {
            temp.Celsius = -300; // below absolute zero - throws!
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Caught: {ex.Message}");
        }

        // --- init-only properties (C# 9+) ---
        Console.WriteLine("\n>> Init-only properties:");
        var point = new ImmutablePoint(3, 4);
        Console.WriteLine($"Point: {point}");
        Console.WriteLine($"Distance from origin: {point.DistanceFromOrigin:F2}");
        // point.X = 5; // ERROR: init-only property
    }
}

/// <summary>
/// Demonstrates init-only properties (set only during object construction).
/// Useful for immutable objects.
/// </summary>
public class ImmutablePoint
{
    public double X { get; init; }
    public double Y { get; init; }

    public ImmutablePoint(double x, double y) { X = x; Y = y; }

    public double DistanceFromOrigin => Math.Sqrt(X * X + Y * Y);

    public override string ToString() => $"({X}, {Y})";
}
