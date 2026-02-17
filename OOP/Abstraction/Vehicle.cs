// ============================================================
// TOPIC: Abstraction & Abstract Classes
//
// Abstract class vs Interface:
//   Abstract class:
//     - CAN have fields, constructors, and implemented methods
//     - A class can inherit from only ONE abstract class
//     - Use when classes share common state and behavior
//
//   Interface:
//     - No state (no fields); defines a contract only
//     - A class can implement MULTIPLE interfaces
//     - Use when unrelated classes need common behavior
//
// 'abstract' keyword:
//   - abstract class  : cannot be instantiated directly
//   - abstract method : has no body; must be overridden in derived class
// ============================================================

namespace LearnCSharp.OOP.Abstraction;

/// <summary>
/// Abstract base class for all vehicles.
/// Contains shared state + some implemented methods + abstract methods
/// that each specific vehicle MUST implement.
/// </summary>
public abstract class Vehicle
{
    // Concrete (non-abstract) fields and properties
    public string Make { get; protected set; }
    public string Model { get; protected set; }
    public int Year { get; protected set; }
    protected double FuelLevel { get; set; } // 0.0 - 1.0

    // Abstract properties: subclass must provide these
    public abstract string FuelType { get; }
    public abstract double FuelCapacityLiters { get; }

    protected Vehicle(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
        FuelLevel = 1.0; // full tank
    }

    // Concrete method: shared by ALL vehicles
    public void DisplayInfo()
    {
        Console.WriteLine($"{Year} {Make} {Model} | Fuel: {FuelType} | Tank: {FuelCapacityLiters}L ({FuelLevel:P0} full)");
    }

    // Abstract method: each vehicle type implements its own version
    public abstract void Refuel(double liters);

    // Abstract method: describes how the vehicle starts
    public abstract void Start();

    // Template method pattern: skeleton defined here, steps in subclasses
    public void StartJourney()
    {
        Console.WriteLine($"--- Starting journey in {Make} {Model} ---");
        Start();
        Accelerate();
        Console.WriteLine("Cruising...");
    }

    // Virtual: has a default implementation but CAN be overridden
    protected virtual void Accelerate()
    {
        Console.WriteLine("Accelerating gradually...");
    }

    public override string ToString() => $"{Year} {Make} {Model} ({FuelType})";
}
