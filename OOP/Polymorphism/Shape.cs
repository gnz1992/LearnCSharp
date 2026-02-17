// ============================================================
// TOPIC: Polymorphism
// "Many forms" - the same method call produces different results
// depending on the actual type of the object.
//
// Two types:
//   1. Runtime polymorphism (virtual/override) - resolved at runtime
//   2. Compile-time polymorphism (method overloading) - resolved at compile time
//
// Key idea: write code that works with the BASE type,
// and C# automatically calls the correct DERIVED implementation.
// ============================================================

namespace LearnCSharp.OOP.Polymorphism;

// Base class for this module's demonstration
public abstract class Shape
{
    public string Color { get; set; }

    protected Shape(string color = "white")
    {
        Color = color;
    }

    public abstract double Area();
    public abstract double Perimeter();

    // Virtual: can be overridden, but has default behavior
    public virtual void Draw()
    {
        Console.WriteLine($"Drawing a {Color} {GetType().Name}...");
    }

    public override string ToString() =>
        $"{Color} {GetType().Name} [Area={Area():F2}, Perimeter={Perimeter():F2}]";
}

public class Circle : Shape
{
    public double Radius { get; private set; }

    public Circle(double radius, string color = "red") : base(color)
    {
        Radius = radius;
    }

    public override double Area() => Math.PI * Radius * Radius;
    public override double Perimeter() => 2 * Math.PI * Radius;

    public override void Draw()
    {
        base.Draw(); // call the base version too
        Console.WriteLine($"  (A circle with radius {Radius:F2})");
    }
}

public class Rectangle : Shape
{
    public double Width { get; private set; }
    public double Height { get; private set; }

    public Rectangle(double width, double height, string color = "blue") : base(color)
    {
        Width = width;
        Height = height;
    }

    public override double Area() => Width * Height;
    public override double Perimeter() => 2 * (Width + Height);

    public override void Draw()
    {
        base.Draw();
        Console.WriteLine($"  (A rectangle {Width:F2} x {Height:F2})");
    }
}

public class Triangle : Shape
{
    public double A { get; private set; }
    public double B { get; private set; }
    public double C { get; private set; }

    public Triangle(double a, double b, double c, string color = "green") : base(color)
    {
        A = a; B = b; C = c;
    }

    public override double Area()
    {
        // Heron's formula
        double s = (A + B + C) / 2;
        return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
    }

    public override double Perimeter() => A + B + C;
}
