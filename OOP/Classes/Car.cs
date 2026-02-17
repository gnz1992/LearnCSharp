namespace LearnCSharp.OOP.Classes;

/// <summary>
/// A class with multiple constructors (constructor overloading).
/// Also demonstrates static members.
/// </summary>
public class Car
{
    // Instance fields - each Car object has its own copy
    public string Make;
    public string Model;
    public int Year;
    public double Speed; // current speed in km/h

    // Static field - shared across ALL Car instances
    public static int TotalCarsCreated = 0;

    // Constructor overloading: multiple constructors with different parameters
    public Car(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
        Speed = 0;
        TotalCarsCreated++;
    }

    // Overloaded constructor: year defaults to current year
    public Car(string make, string model) : this(make, model, DateTime.Now.Year)
    {
    }

    public void Accelerate(double amount)
    {
        Speed += amount;
        Console.WriteLine($"{Make} {Model} accelerates to {Speed} km/h");
    }

    public void Brake(double amount)
    {
        Speed = Math.Max(0, Speed - amount);
        Console.WriteLine($"{Make} {Model} brakes to {Speed} km/h");
    }

    // Static method: called on the class, not an instance
    public static void PrintTotalCars()
    {
        Console.WriteLine($"Total cars created: {TotalCarsCreated}");
    }

    public override string ToString() => $"{Year} {Make} {Model}";
}
