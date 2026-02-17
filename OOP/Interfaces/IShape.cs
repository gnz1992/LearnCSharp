// ============================================================
// TOPIC: Interfaces
// An interface defines a CONTRACT - a set of members that
// any implementing class MUST provide.
//
// Key points:
//   - No implementation (by default) - just method signatures
//   - A class can implement MULTIPLE interfaces (unlike inheritance)
//   - Promotes loose coupling and testability
//   - Named with 'I' prefix by convention (IShape, IDisposable)
//   - C# 8+ allows default interface methods
// ============================================================

namespace LearnCSharp.OOP.Interfaces;

/// <summary>
/// Contract: anything that is a shape must be able to calculate
/// its area, perimeter, and draw itself.
/// </summary>
public interface IShape
{
    // Properties (no body = must be implemented)
    string Name { get; }
    double Area { get; }
    double Perimeter { get; }

    // Method signatures
    void Draw();

    // Default interface method (C# 8+): provides default behavior
    void PrintInfo()
    {
        Console.WriteLine($"Shape: {Name}, Area: {Area:F2}, Perimeter: {Perimeter:F2}");
    }
}
