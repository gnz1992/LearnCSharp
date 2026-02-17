namespace LearnCSharp.OOP.Interfaces;

/// <summary>
/// A second interface. A class can implement both IShape AND IResizable.
/// </summary>
public interface IResizable
{
    void Scale(double factor);
    double ScaleFactor { get; }
}
