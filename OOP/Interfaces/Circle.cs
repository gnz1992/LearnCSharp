namespace LearnCSharp.OOP.Interfaces;

/// <summary>
/// Implements IShape AND IResizable (multiple interfaces).
/// </summary>
public class Circle : IShape, IResizable
{
    private double _radius;
    private double _scaleFactor = 1.0;

    public string Name => "Circle";
    public double Radius => _radius;

    // IShape
    public double Area => Math.PI * _radius * _radius;
    public double Perimeter => 2 * Math.PI * _radius;

    // IResizable
    public double ScaleFactor => _scaleFactor;

    public Circle(double radius)
    {
        if (radius <= 0) throw new ArgumentException("Radius must be positive.");
        _radius = radius;
    }

    public void Draw()
    {
        Console.WriteLine($"Drawing a circle with radius {_radius:F2}");
    }

    public void Scale(double factor)
    {
        if (factor <= 0) throw new ArgumentException("Scale factor must be positive.");
        _radius *= factor;
        _scaleFactor *= factor;
        Console.WriteLine($"Circle scaled by {factor}x. New radius: {_radius:F2}");
    }

    public override string ToString() => $"Circle(r={_radius:F2})";
}
