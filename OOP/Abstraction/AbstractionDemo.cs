namespace LearnCSharp.OOP.Abstraction;

public static class AbstractionDemo
{
    public static void Run()
    {
        // Cannot instantiate abstract class directly:
        // var v = new Vehicle("x","y",2020); // ERROR

        Console.WriteLine(">> Creating concrete vehicles:");
        var gasCar = new GasCar("Ford", "Mustang", 2023);
        var electricCar = new ElectricCar("Tesla", "Model 3", 2023, 75);

        gasCar.DisplayInfo();
        electricCar.DisplayInfo();

        // --- Template method pattern ---
        Console.WriteLine("\n>> Starting journeys (template method):");
        gasCar.StartJourney();
        Console.WriteLine();
        electricCar.StartJourney();

        // --- Treating all vehicles uniformly via abstract class ---
        Console.WriteLine("\n>> Refueling via abstract method:");
        Vehicle[] fleet = { gasCar, electricCar };
        foreach (var vehicle in fleet)
        {
            Console.Write($"{vehicle}: ");
            vehicle.Refuel(30); // each implements this differently
        }

        // --- Abstract class reference ---
        Console.WriteLine("\n>> Storing derived types as base type:");
        Vehicle v1 = new GasCar("Honda", "Civic", 2022);
        Vehicle v2 = new ElectricCar("Rivian", "R1T", 2023, 135);

        v1.Start(); // GasCar.Start()
        v2.Start(); // ElectricCar.Start()

        // Type check
        if (v2 is ElectricCar ev)
            Console.WriteLine($"Battery: {ev.BatteryCapacityKWh} kWh");
    }
}
