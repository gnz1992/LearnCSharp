namespace LearnCSharp.OOP.Inheritance;

/// <summary>
/// Derived class (child). Dog inherits from Animal and adds its own behavior.
/// </summary>
public class Dog : Animal
{
    public string Breed { get; private set; }
    public bool IsVaccinated { get; set; }

    // base(...) calls the Animal constructor first
    public Dog(string name, string breed, int age, bool isVaccinated = true)
        : base(name, "Canis lupus familiaris", age)
    {
        Breed = breed;
        IsVaccinated = isVaccinated;
    }

    // override: replace the base class behavior
    public override void Speak()
    {
        Console.WriteLine($"{Name} says: Woof! Woof!");
    }

    // override + base: extend (not replace) the base behavior
    public override string Describe()
    {
        string baseDesc = base.Describe(); // call parent's version
        return $"{baseDesc}, Breed: {Breed}, Vaccinated: {IsVaccinated}";
    }

    // New method specific to Dog
    public void Fetch(string item)
    {
        Console.WriteLine($"{Name} fetches the {item}!");
    }
}
