namespace LearnCSharp.OOP.Polymorphism;

public static class PolymorphismDemo
{
    public static void Run()
    {
        // --- Runtime polymorphism ---
        Console.WriteLine(">> Runtime polymorphism (virtual/override):");

        // All stored as the base type 'Shape'
        List<Shape> shapes = new()
        {
            new Circle(5, "red"),
            new Rectangle(4, 6, "blue"),
            new Triangle(3, 4, 5, "green"),
            new Circle(2, "purple"),
            new Rectangle(10, 3, "orange")
        };

        // The SAME Draw() call produces DIFFERENT output depending on type
        foreach (var shape in shapes)
        {
            shape.Draw(); // C# picks the right override at runtime
        }

        // --- Using polymorphism for calculations ---
        Console.WriteLine("\n>> Calculating total area of all shapes:");
        double totalArea = TotalArea(shapes);
        Console.WriteLine($"Total area: {totalArea:F2}");

        Console.WriteLine("\n>> Finding the largest shape:");
        Shape largest = FindLargest(shapes);
        Console.WriteLine($"Largest: {largest}");

        // --- Compile-time polymorphism (method overloading) ---
        Console.WriteLine("\n>> Method overloading (compile-time polymorphism):");
        var calc = new Calculator();

        Console.WriteLine(calc.Add(2, 3));          // int overload
        Console.WriteLine(calc.Add(2.5, 3.1));      // double overload
        Console.WriteLine(calc.Add(1, 2, 3));        // 3-param overload
        Console.WriteLine(calc.Add("Hello, ", "C#")); // string overload

        calc.Print("Hello!");
        calc.Print("Repeat!", 3);

        // --- Polymorphism in practice: Strategy-like pattern ---
        Console.WriteLine("\n>> Polymorphic sorting:");
        shapes.Sort((a, b) => a.Area().CompareTo(b.Area())); // sort by area
        Console.WriteLine("Shapes sorted by area (ascending):");
        foreach (var s in shapes)
            Console.WriteLine($"  {s}");
    }

    // This method works for ANY Shape - that's polymorphism's power
    private static double TotalArea(IEnumerable<Shape> shapes)
    {
        double total = 0;
        foreach (var s in shapes)
            total += s.Area(); // correct Area() is called for each type
        return total;
    }

    private static Shape FindLargest(List<Shape> shapes)
    {
        Shape largest = shapes[0];
        foreach (var s in shapes)
            if (s.Area() > largest.Area())
                largest = s;
        return largest;
    }
}
