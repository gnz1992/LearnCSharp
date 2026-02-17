namespace LearnCSharp.OOP.Inheritance;

/// <summary>
/// Multi-level inheritance: GuideDog -> Dog -> Animal
/// </summary>
public class GuideDog : Dog
{
    public string Owner { get; private set; }
    public string CertificationId { get; private set; }

    public GuideDog(string name, string breed, int age, string owner, string certId)
        : base(name, breed, age, isVaccinated: true)
    {
        Owner = owner;
        CertificationId = certId;
    }

    // sealed override: no further class can override this
    public sealed override void Speak()
    {
        Console.WriteLine($"{Name} (guide dog) responds calmly.");
    }

    public override string Describe()
    {
        return $"{base.Describe()}, Owner: {Owner}, Cert: {CertificationId}";
    }

    public void Guide()
    {
        Console.WriteLine($"{Name} guides {Owner} safely across the street.");
    }
}
