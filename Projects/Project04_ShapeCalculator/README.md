# Project 4: Shape Calculator

**Difficulty:** Intermediate
**OOP Focus:** Interfaces, Multiple Interface Implementation, Default Interface Methods, Loose Coupling

---

## The Story

You are building a geometry toolkit. Different shapes need to be calculated,
drawn (as ASCII art), compared, and grouped. The key design challenge: use
**interfaces** so that unrelated classes can share behavior without being
forced into an inheritance hierarchy.

---

## Interfaces to define

### `IShape`
- `string Name { get; }`
- `double Area { get; }`
- `double Perimeter { get; }`
- Default method: `void PrintInfo()` - prints name, area, perimeter (you implement this once in the interface)

### `IDrawable`
- `void DrawAscii()` - prints an ASCII art approximation of the shape to the console

### `IComparable<IShape>` (built-in .NET interface)
- Lets shapes be sorted by area
- Implement this on each concrete shape class

### `IScalable`
- `void Scale(double factor)` - resize the shape by multiplying its dimensions by the factor
- `IShape GetScaled(double factor)` - returns a NEW shape (the original is unchanged) at the scaled size

### `IShapeGroup`
- `void Add(IShape shape)`
- `void Remove(IShape shape)`
- `double TotalArea { get; }`
- `double TotalPerimeter { get; }`
- `IShape Largest { get; }`
- `IShape Smallest { get; }`
- `void PrintAll()`

---

## Concrete shapes to implement

Each shape must implement `IShape`, `IDrawable`, and `IScalable`.
Also implement `IComparable<IShape>` to allow sorting.

| Shape | Properties | Area Formula | Perimeter Formula |
|-------|-----------|-------------|------------------|
| `Circle` | Radius | π × r² | 2 × π × r |
| `Rectangle` | Width, Height | w × h | 2×(w+h) |
| `Square` | Side | s² | 4 × s |
| `Triangle` | SideA, SideB, SideC | Heron's formula | a+b+c |
| `RightTriangle` | Base, Height | ½ × b × h | b + h + hypotenuse |

---

### `ShapeCollection` class
- Implements `IShapeGroup`
- Has a name (e.g. "My Shapes")
- Internally holds a `List<IShape>`
- `PrintAll()` calls `PrintInfo()` on each shape (the default interface method)

---

## What `Program.cs` should demonstrate

1. Create at least two of each shape type
2. Call `PrintInfo()` on each (uses the default interface method)
3. Call `DrawAscii()` on each
4. Add them all to a `ShapeCollection` and print totals
5. Sort the shapes by area and print the sorted order
6. Scale one shape and show before/after areas
7. Use `IShape` as the variable type (not `Circle`, `Rectangle`, etc.) to show loose coupling

---

## ASCII art guidance (for DrawAscii)

You don't need to draw perfect shapes - approximate them:

```
Circle (radius 3):
   ***
  *   *
 *     *
  *   *
   ***

Rectangle (4x2):
****
*  *
****

Triangle (rough):
  *
 * *
*****
```

Keep it simple - the goal is to implement the interface, not create perfect art.

---

## Requirements & Constraints

- All shape variables in `Program.cs` should be typed as `IShape`, not the concrete type (e.g. `IShape s = new Circle(5)`) - this demonstrates loose coupling
- `Square` should NOT inherit from `Rectangle` - instead implement `IShape` independently. Think about why this is the right design.
- `GetScaled()` must return a brand-new object - do not modify the original
- Validate inputs in constructors: negative or zero dimensions should throw `ArgumentException`

---

## Hints (not code - just direction)

- For Heron's formula (triangle area): `s = (a+b+c)/2`, then `area = sqrt(s*(s-a)*(s-b)*(s-c))`
- For `IComparable<IShape>`, implement `CompareTo(IShape? other)` - return negative if `this` is smaller, 0 if equal, positive if larger
- Once `IComparable<IShape>` is implemented, you can call `.Sort()` on a `List<IShape>` directly
- For sorting in `Program.cs`, put all shapes in a `List<IShape>` and call `.Sort()`
- Default interface methods are defined in the interface body itself with a `{ }` block - implementing classes inherit them for free

---

## Bonus Challenges

1. **`IExportable` interface** - add a `string ToCSV()` method. Implement it on all shapes and write the results to a file.
2. **`ShapeFactory` static class** - a `Create(string type, params double[] dimensions)` method that returns an `IShape` based on a string name.
3. **Canvas** - a `Canvas` class with a `DrawAll()` method that draws all added shapes to the console one by one.
4. **Intersecting shapes** - add an `Intersects(IShape other)` method. Implement it at least for two circles (distance between centers < sum of radii).
5. **Generic `ShapeCollection<T>`** - rewrite `ShapeCollection` as a generic class that only accepts shapes of a specific type.
