namespace LearnCSharp.OOP.Interfaces;

public static class InterfacesDemo
{
    public static void Run()
    {
        // --- Implementing interfaces ---
        Console.WriteLine(">> Shapes via IShape interface:");
        var circle = new Circle(5);
        var rect = new Rectangle(4, 6);

        // Using the interface's default method
        circle.PrintInfo();
        rect.PrintInfo();

        circle.Draw();
        rect.Draw();

        // --- Storing different types via the interface ---
        Console.WriteLine("\n>> Polymorphism through interface:");
        IShape[] shapes = { circle, rect, new Circle(3), new Rectangle(10, 2) };

        double totalArea = 0;
        foreach (IShape shape in shapes)
        {
            shape.Draw();
            totalArea += shape.Area;
        }
        Console.WriteLine($"Total area of all shapes: {totalArea:F2}");

        // --- Multiple interfaces ---
        Console.WriteLine("\n>> IResizable interface:");
        IResizable resizableCircle = circle;
        resizableCircle.Scale(2.0);
        circle.PrintInfo(); // area is now 4x bigger

        // --- Checking if an object implements an interface ---
        Console.WriteLine("\n>> Interface type checking:");
        object[] items = { circle, rect, "hello", 42, new Circle(1) };
        foreach (var item in items)
        {
            if (item is IShape s)
                Console.WriteLine($"  {item} is a shape with area {s.Area:F2}");
            else
                Console.WriteLine($"  {item} is NOT a shape");
        }

        // --- Separating concerns with interface ---
        Console.WriteLine("\n>> Using interface as parameter type (loose coupling):");
        PrintLargestShape(shapes);
    }

    // This method accepts ANY IShape - decoupled from Circle or Rectangle
    private static void PrintLargestShape(IShape[] shapes)
    {
        IShape? largest = null;
        foreach (var shape in shapes)
        {
            if (largest == null || shape.Area > largest.Area)
                largest = shape;
        }
        Console.WriteLine($"Largest shape: {largest} with area {largest?.Area:F2}");
    }
}
