// ============================================================
// TOPIC: Classes & Objects
// A class is a blueprint for creating objects.
// An object is an instance of a class.
// ============================================================

namespace LearnCSharp.OOP.Classes;

/// <summary>
/// A simple class representing a Person.
/// Classes group related data (fields/properties) and behavior (methods).
/// </summary>
public class Person
{
    // Fields: variables that belong to the class
    public string Name;
    public int Age;

    // Constructor: called when creating a new object with 'new'
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    // Method: behavior the object can perform
    public void Greet()
    {
        Console.WriteLine($"Hi, I'm {Name} and I'm {Age} years old.");
    }

    public string GetInfo()
    {
        return $"Person: {Name}, Age: {Age}";
    }

    // Override ToString() so Console.WriteLine(person) prints nicely
    public override string ToString() => GetInfo();
}
