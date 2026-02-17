namespace LearnCSharp.OOP.Abstraction;

public class ElectricCar : Vehicle
{
    public override string FuelType => "Electric";
    public override double FuelCapacityLiters => 0; // no tank

    // Extra: battery capacity in kWh
    public double BatteryCapacityKWh { get; private set; }
    public double BatteryLevel { get; private set; } // 0.0 - 1.0

    public ElectricCar(string make, string model, int year, double batteryKWh)
        : base(make, model, year)
    {
        BatteryCapacityKWh = batteryKWh;
        BatteryLevel = 1.0;
    }

    // Abstract method implemented differently for electric car
    public override void Refuel(double kWh)
    {
        double space = BatteryCapacityKWh * (1 - BatteryLevel);
        double charged = Math.Min(kWh, space);
        BatteryLevel += charged / BatteryCapacityKWh;
        Console.WriteLine($"Charged {charged:F1} kWh. Battery: {BatteryLevel:P0}");
    }

    public override void Start()
    {
        Console.WriteLine("Pressing power button... [silence] Ready to drive silently.");
    }

    protected override void Accelerate()
    {
        Console.WriteLine("Instant torque - smoothly accelerating to speed.");
    }

    public override string ToString() =>
        $"{Year} {Make} {Model} (Electric, {BatteryCapacityKWh}kWh)";
}
