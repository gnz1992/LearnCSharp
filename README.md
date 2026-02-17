# LearnCSharp - OOP Edition

A structured C# console project for learning Object-Oriented Programming with .NET 8.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

## Run the project

```bash
dotnet run
```

## Project Structure

```
LearnCSharp/
├── LearnCSharp.csproj
├── Program.cs                      # Entry point - runs all modules
└── OOP/
    ├── Classes/                    # MODULE 1: Classes & Objects
    │   ├── Person.cs               # Basic class: fields, constructor, methods
    │   ├── Car.cs                  # Static members, constructor overloading
    │   └── ClassesDemo.cs
    │
    ├── Encapsulation/              # MODULE 2: Encapsulation
    │   ├── BankAccount.cs          # Private fields, public methods, properties
    │   ├── Temperature.cs          # Property validation, computed properties
    │   └── EncapsulationDemo.cs
    │
    ├── Inheritance/                # MODULE 3: Inheritance
    │   ├── Animal.cs               # Base class: virtual methods
    │   ├── Dog.cs                  # Derived class: override, base()
    │   ├── Cat.cs                  # Another derived class
    │   ├── GuideDog.cs             # Multi-level: GuideDog -> Dog -> Animal
    │   └── InheritanceDemo.cs
    │
    ├── Interfaces/                 # MODULE 4: Interfaces
    │   ├── IShape.cs               # Interface with default method (C# 8+)
    │   ├── IResizable.cs           # Second interface (multiple implementation)
    │   ├── Circle.cs               # Implements IShape + IResizable
    │   ├── Rectangle.cs            # Implements IShape + IResizable
    │   └── InterfacesDemo.cs
    │
    ├── Abstraction/                # MODULE 5: Abstract Classes
    │   ├── Vehicle.cs              # Abstract class: abstract + virtual methods
    │   ├── GasCar.cs               # Concrete implementation
    │   ├── ElectricCar.cs          # Different concrete implementation
    │   └── AbstractionDemo.cs
    │
    └── Polymorphism/               # MODULE 6: Polymorphism
        ├── Shape.cs                # Abstract base + Circle/Rectangle/Triangle
        ├── MethodOverloading.cs    # Compile-time polymorphism
        └── PolymorphismDemo.cs
```

## OOP Concepts Covered

| Module | Concept | Key C# Keywords |
|--------|---------|----------------|
| 1 | Classes & Objects | `class`, `new`, `static` |
| 2 | Encapsulation | `private`, `public`, `protected`, properties |
| 3 | Inheritance | `:`, `base`, `virtual`, `override`, `sealed` |
| 4 | Interfaces | `interface`, `implements` (`:`) |
| 5 | Abstraction | `abstract class`, `abstract method` |
| 6 | Polymorphism | runtime dispatch, method overloading |

## Learning Tips

1. **Read each file top-to-bottom** - comments explain the concept before the code.
2. **Run the project** after each module to see the output.
3. **Experiment** - change values, add new classes, break things intentionally.
4. **Study order**: Classes → Encapsulation → Inheritance → Interfaces → Abstraction → Polymorphism

## Key Concepts Quick Reference

### Classes
```csharp
public class Dog { }          // define class
var dog = new Dog();          // create object (instance)
```

### Encapsulation
```csharp
private int _field;           // hidden data
public int Field { get; set; } // controlled access via property
```

### Inheritance
```csharp
class Dog : Animal { }        // Dog inherits from Animal
public override void Speak() { base.Speak(); } // override + call parent
```

### Interfaces
```csharp
interface IShape { double Area { get; } }  // contract
class Circle : IShape { ... }               // must implement Area
```

### Abstract Classes
```csharp
abstract class Vehicle { abstract void Start(); } // can't instantiate
class Car : Vehicle { override void Start() { } } // must implement Start()
```

### Polymorphism
```csharp
Shape s = new Circle(5);   // base type reference
s.Area();                  // calls Circle.Area() at runtime
```
