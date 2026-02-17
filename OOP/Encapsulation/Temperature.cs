namespace LearnCSharp.OOP.Encapsulation;

/// <summary>
/// Demonstrates properties with validation in the setter.
/// Always stores Celsius internally; exposes Fahrenheit via a computed property.
/// </summary>
public class Temperature
{
    private double _celsius;

    // Property with getter and setter logic
    public double Celsius
    {
        get => _celsius;
        set
        {
            // Validation: absolute zero is -273.15°C
            if (value < -273.15)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Temperature cannot be below absolute zero (-273.15°C).");
            _celsius = value;
        }
    }

    // Computed (derived) property - no backing field needed
    public double Fahrenheit
    {
        get => _celsius * 9 / 5 + 32;
        set => Celsius = (value - 32) * 5 / 9; // convert and store as Celsius
    }

    public double Kelvin
    {
        get => _celsius + 273.15;
        set => Celsius = value - 273.15;
    }

    public Temperature(double celsius = 0)
    {
        Celsius = celsius; // goes through the property setter (with validation)
    }

    public override string ToString() =>
        $"{Celsius:F1}°C / {Fahrenheit:F1}°F / {Kelvin:F1}K";
}
