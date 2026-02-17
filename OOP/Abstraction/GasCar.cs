namespace LearnCSharp.OOP.Abstraction;

public class GasCar : Vehicle
{
    public override string FuelType => "Gasoline";
    public override double FuelCapacityLiters => 60.0;

    public GasCar(string make, string model, int year)
        : base(make, model, year)
    {
    }

    public override void Refuel(double liters)
    {
        double space = FuelCapacityLiters * (1 - FuelLevel);
        double added = Math.Min(liters, space);
        FuelLevel += added / FuelCapacityLiters;
        Console.WriteLine($"Added {added:F1}L of gasoline. Tank: {FuelLevel:P0}");
    }

    public override void Start()
    {
        Console.WriteLine("Turning ignition key... Vroom! Engine is running.");
    }

    protected override void Accelerate()
    {
        Console.WriteLine("Stepping on the gas pedal, engine revving...");
    }
}
