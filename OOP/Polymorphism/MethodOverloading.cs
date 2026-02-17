namespace LearnCSharp.OOP.Polymorphism;

/// <summary>
/// Compile-time polymorphism: method overloading.
/// Same method name, different parameter lists.
/// The compiler picks the right one based on the arguments provided.
/// </summary>
public class Calculator
{
    // Overloaded Add - works with different types
    public int Add(int a, int b) => a + b;
    public double Add(double a, double b) => a + b;
    public int Add(int a, int b, int c) => a + b + c;
    public string Add(string a, string b) => a + b; // concatenation

    // Overloaded Print - different parameter counts
    public void Print(string message)
    {
        Console.WriteLine(message);
    }

    public void Print(string message, int times)
    {
        for (int i = 0; i < times; i++)
            Console.WriteLine($"[{i + 1}] {message}");
    }

    public void Print(string message, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = prev;
    }
}
