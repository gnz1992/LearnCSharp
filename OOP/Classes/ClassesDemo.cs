namespace LearnCSharp.OOP.Classes;

public static class ClassesDemo
{
    public static void Run()
    {
        // --- Creating objects (instances) ---
        Console.WriteLine(">> Creating Person objects:");
        var alice = new Person("Alice", 30);
        var bob = new Person("Bob", 25);

        alice.Greet();
        bob.Greet();
        Console.WriteLine(alice); // calls ToString()

        // --- Modifying fields directly ---
        bob.Age = 26; // birthday!
        Console.WriteLine($"Bob's updated age: {bob.Age}");

        // --- Car with constructor overloading ---
        Console.WriteLine("\n>> Creating Car objects:");
        var car1 = new Car("Toyota", "Corolla", 2022);
        var car2 = new Car("BMW", "M3"); // uses current year

        Console.WriteLine($"Car 1: {car1}");
        Console.WriteLine($"Car 2: {car2}");

        car1.Accelerate(60);
        car1.Accelerate(40);
        car1.Brake(30);

        // --- Static members ---
        Console.WriteLine();
        Car.PrintTotalCars(); // called on the class itself

        // --- Value types vs Reference types ---
        Console.WriteLine("\n>> Reference type behavior:");
        var original = new Person("Charlie", 20);
        var reference = original; // both point to the SAME object
        reference.Name = "Dave";
        Console.WriteLine($"original.Name = {original.Name}"); // "Dave" - same object!

        // To get a separate copy, create a new object:
        var copy = new Person(original.Name, original.Age);
        copy.Name = "Eve";
        Console.WriteLine($"original.Name = {original.Name}"); // still "Dave"
        Console.WriteLine($"copy.Name     = {copy.Name}");     // "Eve"
    }
}
