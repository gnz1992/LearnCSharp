namespace LearnCSharp.OOP.Interfaces;

/// <summary>
/// Another IShape implementation. Different class, same contract.
/// </summary>
public class Rectangle : IShape, IResizable
{
    private double _width;
    private double _height;
    private double _scaleFactor = 1.0;

    public string Name => "Rectangle";
    public double Width => _width;
    public double Height => _height;

    // IShape
    public double Area => _width * _height;
    public double Perimeter => 2 * (_width + _height);

    // IResizable
    public double ScaleFactor => _scaleFactor;

    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public void Draw()
    {
        Console.WriteLine($"Drawing a rectangle {_width:F2}w x {_height:F2}h");
    }

    public void Scale(double factor)
    {
        _width *= factor;
        _height *= factor;
        _scaleFactor *= factor;
        Console.WriteLine($"Rectangle scaled by {factor}x. New: {_width:F2} x {_height:F2}");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Shape: {Name}, Area: {Area:F2}, Perimeter: {Perimeter:F2}");
    }

    public override string ToString() => $"Rectangle({_width:F2} x {_height:F2})";
}
