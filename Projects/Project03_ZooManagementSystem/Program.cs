// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");


public abstract class Animal
{
    protected Animal(string name, int age, double weight, bool isHealthy, double dailyFoodRequirementKg)
    {
        Name = name;
        Age = age;
        Weight = weight;
        IsHealthy = isHealthy;
        DailyFoodRequirementKg = dailyFoodRequirementKg;
    }

    public string Name { get; set; }
    public int Age { get; set; }
    public double Weight { get; set; }
    public bool IsHealthy { get; set; }
    public double DailyFoodRequirementKg { get; set; }
    public abstract void MakeSound();
    public abstract void Move();
    public virtual void Eat(double kg)
    {
        if (kg >= DailyFoodRequirementKg)
        {
            System.Console.WriteLine($"{Name} ate {kg} - it is satisfied");
        }
        else
        {
            System.Console.WriteLine($"{Name} ate {kg} - it is not statisfied, he need more: {DailyFoodRequirementKg - kg}");
        }
    }
    public void Sleep() => System.Console.WriteLine($"{Name} is sleeping");

    public override string ToString() =>  $"{Name} {Age} {Weight}";

}

public abstract class Mammal : Animal
{
    protected Mammal(string furColor, string name, int age, double weight, bool isHealthy, double dailyFoodRequirementKg) : base(name, age, weight, isHealthy, dailyFoodRequirementKg)
    {
        FurColor = furColor;
    }

    public string FurColor { get; set; }
    public abstract void FeedYoung();

    public override void Move()
    {
        System.Console.WriteLine("walks on land");
    }

    public override void MakeSound()
    {
        System.Console.WriteLine("mammal sound");
    }

}
public abstract class Bird : Animal
{
    protected Bird(string name, int age, double weight, bool isHealthy, double dailyFoodRequirementKg) : base(name, age, weight, isHealthy, dailyFoodRequirementKg)
    {
    }

    public bool CanFly { get; set; }

    public abstract void LayEgg();
    public override void Move()
    {
        if (CanFly)
        {
            System.Console.WriteLine("it flies");
        }
        else
        {
            System.Console.WriteLine("it waddles");
        }
    }

     public override void MakeSound()
    {
        System.Console.WriteLine("bird sound");
    }

}
public abstract class Reptile : Animal
{
    protected Reptile(string name, int age, double weight, bool isHealthy, double dailyFoodRequirementKg) : base(name, age, weight, isHealthy, dailyFoodRequirementKg)
    {
    }

    public bool IsVenomous { get; set; }
    public void Bask() => System.Console.WriteLine("warming up in sun");
    public override void Move()
    {
        System.Console.WriteLine("it crawls");
    }
     public override void MakeSound()
    {
        System.Console.WriteLine("reptile sound");
    }
}

public class Lion : Mammal
{
    public Lion(string furColor, string name, int age, double weight, bool isHealthy, double dailyFoodRequirementKg) : base(furColor, name, age, weight, isHealthy, dailyFoodRequirementKg)
    {
    }

    public void RoarLoudly() => System.Console.WriteLine("roas loudly!!");

    public override void FeedYoung()
    {
        System.Console.WriteLine("feeding lion babys young");
    }
}

public class Elephant : Mammal
{
    public Elephant(string furColor, string name, int age, double weight, bool isHealthy, double dailyFoodRequirementKg) : base(furColor, name, age, weight, isHealthy, dailyFoodRequirementKg)
    {
    }

    public override void FeedYoung()
    {
        System.Console.WriteLine("feeding elephant young");
    }

    public void UsesTrunk(string action) => System.Console.WriteLine(action);
}

public class Dolphin : Mammal
{
    public int JumpHeight {get; set;}
    public Dolphin(string furColor, string name, int age, double weight, bool isHealthy, double dailyFoodRequirementKg) : base(furColor, name, age, weight, isHealthy, dailyFoodRequirementKg)
    {
    }

    public override void FeedYoung()
    {
        Console.WriteLine("feeding dlophin baby");
    }

    public void PerformTrick() => Console.WriteLine("dolphin trick");
}

public class Parrot : Bird
{
    public Parrot(string name, int age, double weight, bool isHealthy, double dailyFoodRequirementKg) : base(name, age, weight, isHealthy, dailyFoodRequirementKg)
    {
    }

    public override void LayEgg()
    {
        System.Console.WriteLine("lays egg");
    }

}

public class Enclousure
{
    public string Name { get; set; }
    public List<Animal> Animals { get; set; } = new();
    public int MaxCapacity { get; set; }
    private double _totalDailyFoodKg;
    public double TotalDailyFoodKg
    {
        get { return Animals.Sum(a => a.DailyFoodRequirementKg); }
        set { _totalDailyFoodKg = value; }
    }
    
    public void PrintAnimals() => Animals.ForEach(a => System.Console.WriteLine(a.ToString()));
}

public class Zoo
{
    public string Name { get; set; }
    public List<Enclousure> Enclousures { get; set; }

    public void FeedAll()
    {
        foreach (var e in Enclousures)
        {
            e.Animals.ForEach(a => a.Eat(e.TotalDailyFoodKg));
        }
    }

    public void MorningRoutine()
    {
        foreach (var e in Enclousures)
        {
            foreach (var a in e.Animals)
            {
                a.Move();
                a.MakeSound();
            }
        }
    }
}