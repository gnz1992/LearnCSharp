namespace LearnCSharp.OOP.Inheritance;

public class Cat : Animal
{
    public bool IsIndoor { get; private set; }

    public Cat(string name, int age, bool isIndoor = true)
        : base(name, "Felis catus", age)
    {
        IsIndoor = isIndoor;
    }

    public override void Speak()
    {
        Console.WriteLine($"{Name} says: Meow~");
    }

    public override string Describe()
    {
        return $"{base.Describe()}, Indoor: {IsIndoor}";
    }

    public void Purr()
    {
        Console.WriteLine($"{Name} purrs contentedly...");
    }
}
