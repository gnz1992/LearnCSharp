# Project 3: Zoo Management System

**Difficulty:** Intermediate
**OOP Focus:** Inheritance, Polymorphism, Abstract Classes, Method Overriding, `is`/`as`

---

## The Story

You are building a zoo management system. The zoo has many different animals
with shared behaviors but also unique traits. Keepers need to feed animals,
hear them make sounds, and get daily status reports.

This project is designed specifically to force you to use **inheritance** and
**polymorphism** - you will feel the pain of NOT using them if you try to
avoid them.

---

## Class Hierarchy to build

```
Animal (abstract base)
├── Mammal (abstract)
│   ├── Lion
│   ├── Elephant
│   └── Dolphin
├── Bird (abstract)
│   ├── Parrot
│   └── Penguin
└── Reptile (abstract)
    ├── Crocodile
    └── Tortoise
```

---

## What each class must have

### `Animal` (abstract)
- Properties: Name, Age, Weight (kg), IsHealthy, DailyFoodRequirementKg
- Abstract methods:
  - `MakeSound()` - each animal makes a unique sound
  - `Move()` - describes how the animal moves (runs, flies, swims...)
- Virtual method:
  - `Eat(double kg)` - prints that the animal ate X kg. If kg >= DailyFoodRequirementKg, it's satisfied
- Non-overridable method:
  - `Sleep()` - all animals sleep the same way (print a standard message)
- `ToString()` - shows name, species, age, and health status

### `Mammal` (abstract, extends Animal)
- Additional property: `FurColor`
- Additional abstract method: `FeedYoung()` - mammals nurse/feed their young
- Override `Move()` with a default "walks on land" (can be overridden further)

### `Bird` (abstract, extends Animal)
- Additional property: `CanFly` (bool)
- Additional abstract method: `LayEgg()`
- Override `Move()` - flies if CanFly, otherwise walks/waddles

### `Reptile` (abstract, extends Animal)
- Additional property: `IsVenomous` (bool)
- Additional method: `Bask()` - reptiles bask in the sun to warm up
- Override `Move()` - crawls or swims

### Concrete classes (at least these):
Each must:
- Call `base(...)` constructor properly
- Implement all abstract methods from its parent chain
- Have at least one **unique property or method** that only that animal has

| Class | Unique feature idea |
|-------|-------------------|
| `Lion` | `RoarLoudly()` - a more powerful roar than `MakeSound()` |
| `Elephant` | `UsesTrunk(string action)` - spray water, pick up object, etc. |
| `Dolphin` | `JumpHeight` property; `PerformTrick()` method |
| `Parrot` | `LearnedWords` list; `Speak(string word)` to add/say words |
| `Penguin` | `CanFly` is always false; `SwimSpeed` property |
| `Crocodile` | `JawStrength` property; `SnapJaws()` |
| `Tortoise` | `ShellHardness` property; `RetractIntoShell()` |

---

### `Enclosure`
- Has a name, a maximum capacity, and a list of Animals
- Can add/remove an animal (respect max capacity)
- Can print all animals in it
- Has a `TotalDailyFoodKg` property - sum of all animals' requirements

### `Zoo`
- Has a name and a list of Enclosures
- Can add/find an enclosure
- Method `DailyReport()` - prints every enclosure and every animal in it
- Method `FeedAll()` - calls `Eat()` on every animal with their required food amount
- Method `MorningRoutine()` - calls `MakeSound()`, then `Move()` for every animal

---

## Example console output

```
=== Savannah Zone ===
  Simba [Lion, 5y, 190kg] - Healthy
  Dumbo [Elephant, 12y, 4500kg] - Healthy

=== Morning Routine ===
Simba roars: ROAAAAR!
Simba moves: Simba prowls across the savannah.
Dumbo rumbles: Bruuummm...
Dumbo moves: Dumbo lumbers forward on all four legs.

=== Feeding Time ===
Simba eats 8.0 kg of meat. Satisfied!
Dumbo eats 150.0 kg of vegetation. Satisfied!
```

---

## Requirements & Constraints

- You **must** use `abstract` for the animal hierarchy - no giant `if/else` chains
- The `Zoo.MorningRoutine()` method must work by looping through `Animal` references - NOT by checking the type with `if (animal is Lion)`
- The `Enclosure` must hold a `List<Animal>` (not separate lists per type)
- `DailyFoodRequirementKg` must be set differently for each concrete class

---

## Hints (not code - just direction)

- Start from the top: implement `Animal` fully, then `Mammal`/`Bird`/`Reptile`, then concrete classes
- Each concrete class constructor should call `base(name, age, weight)` up the chain
- For `MorningRoutine()`, just loop through all animals and call the virtual/abstract methods - C# handles calling the right version automatically (that's polymorphism!)
- The `is` keyword is useful in `DailyReport()` if you want to print extra info: `if (animal is Dolphin d) Console.WriteLine(d.JumpHeight)`
- `abstract` methods have no body `{ }` - the subclass is forced to provide the body

---

## Bonus Challenges

1. **Endangered flag** - add an `IsEndangered` bool to Animal. The daily report highlights endangered animals.
2. **Predator/Prey** - add a method to check if two animals can safely share an enclosure.
3. **Breeding program** - if two animals of the same concrete type are in the same enclosure, they can produce an offspring (new object of the same type).
4. **Visitor system** - `Visitor` class with a `VisitZoo(Zoo zoo)` method that calls `MakeSound()` on every animal and rates the experience.
5. **Health events** - animals can get sick (`IsHealthy = false`). A `Vet` class has a `Treat(Animal a)` method that restores health.
