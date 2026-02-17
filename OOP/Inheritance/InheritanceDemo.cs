namespace LearnCSharp.OOP.Inheritance;

public static class InheritanceDemo
{
    public static void Run()
    {
        // --- Basic inheritance ---
        Console.WriteLine(">> Basic inheritance:");
        var dog = new Dog("Rex", "German Shepherd", 3);
        var cat = new Cat("Whiskers", 5);

        Console.WriteLine(dog.Describe());
        Console.WriteLine(cat.Describe());

        dog.Speak();
        cat.Speak();
        dog.Breathe(); // inherited from Animal
        dog.Fetch("ball");
        cat.Purr();

        // --- Multi-level inheritance ---
        Console.WriteLine("\n>> Multi-level inheritance (GuideDog -> Dog -> Animal):");
        var guide = new GuideDog("Buddy", "Labrador", 4, "John", "GD-2024-001");
        Console.WriteLine(guide.Describe());
        guide.Speak();
        guide.Guide();
        guide.Fetch("toy"); // inherited from Dog

        // --- is and as: type checking ---
        Console.WriteLine("\n>> Type checking with 'is' and 'as':");
        Animal[] animals = { dog, cat, guide, new Dog("Fido", "Poodle", 2) };

        foreach (var animal in animals)
        {
            Console.Write($"{animal.Name}: ");

            if (animal is GuideDog gd)
                Console.WriteLine($"GuideDog (owner: {gd.Owner})");
            else if (animal is Dog d)
                Console.WriteLine($"Dog (breed: {d.Breed})");
            else if (animal is Cat c)
                Console.WriteLine($"Cat (indoor: {c.IsIndoor})");

            // 'as' returns null instead of throwing if cast fails
            var maybeDog = animal as Dog;
            if (maybeDog != null)
                maybeDog.Fetch("stick");
        }
    }
}
