// ============================================================
// TOPIC: Inheritance
// Inheritance lets a class (child/derived) inherit fields,
// properties, and methods from another class (parent/base).
//
// Key keywords:
//   : BaseClass        - inherit from base class
//   base(...)          - call base class constructor
//   virtual            - method can be overridden in derived class
//   override           - override a virtual method
//   sealed             - prevent further overriding
// ============================================================

namespace LearnCSharp.OOP.Inheritance;

/// <summary>
/// Base class (parent). All animals share these characteristics.
/// </summary>
public class Animal
{
    public string Name { get; protected set; }
    public string Species { get; protected set; }
    public int Age { get; protected set; }

    // Constructor
    public Animal(string name, string species, int age)
    {
        Name = name;
        Species = species;
        Age = age;
    }

    // virtual: subclasses CAN override this
    public virtual void Speak()
    {
        Console.WriteLine($"{Name} makes a sound...");
    }

    // virtual: subclasses CAN override this
    public virtual string Describe()
    {
        return $"{Name} is a {Species}, age {Age}";
    }

    // Not virtual: subclasses CANNOT override this
    public void Breathe()
    {
        Console.WriteLine($"{Name} breathes.");
    }

    public override string ToString() => Describe();
}
