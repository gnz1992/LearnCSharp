# Project 1: Student Grade Manager

**Difficulty:** Beginner
**OOP Focus:** Classes, Objects, Properties, Methods, Lists, Constructors

---

## The Story

You are building a simple console application for a teacher who wants to manage
students and their grades. The teacher can add students, record their grades, and
view a summary report at the end.

---

## What you need to build

### Classes to create

**`Student`**
- Has a name, a student ID (auto-generated or provided), and a list of grades
- Can add a grade (a number between 0 and 100)
- Can calculate the average of all grades
- Can return the highest and lowest grade
- Can return a letter grade based on the average:
  - 90-100 → A
  - 80-89  → B
  - 70-79  → C
  - 60-69  → D
  - below 60 → F
- Has a readable `ToString()` representation

**`Classroom`**
- Has a name (e.g. "Math 101") and a list of students
- Can add a student
- Can find a student by name
- Can print a full report of all students and their averages
- Can return the top-performing student (highest average)
- Can return the class average (average of all student averages)

**`Program.cs`**
- Creates a Classroom
- Adds at least 4 students with different grades
- Prints the full report
- Prints the top student
- Prints the class average

---

## Example console output (yours may look different)

```
=== Math 101 - Grade Report ===

Student: Alice (ID: S001)
  Grades: 92, 85, 78, 90
  Average: 86.25  |  Letter Grade: B
  Highest: 92  |  Lowest: 78

Student: Bob (ID: S002)
  Grades: 55, 60, 70
  Average: 61.67  |  Letter Grade: D
  Highest: 70  |  Lowest: 55

...

Top Student: Alice (86.25)
Class Average: 74.10
```

---

## Requirements & Constraints

- Grades must be validated: reject any grade not between 0 and 100 (print an error message)
- A student cannot have zero grades when calculating average (handle this gracefully)
- Student IDs should be unique - you decide how to generate them
- Use `List<T>` for collections, not arrays

---

## Hints (not code - just direction)

- A `List<double>` can hold the grades for each student
- Use `foreach` to loop through grades when calculating average
- `Math.Max` and `Math.Min` work on two values at a time - think about how to use them across a whole list, or look up `LINQ` methods `.Max()` and `.Min()`
- For letter grade: a chain of `if / else if / else` is the simplest approach
- For finding the top student, loop through all students and keep track of the one with the highest average so far
- `string.IsNullOrWhiteSpace()` is useful for validating names

---

## Bonus Challenges

1. **Remove a student** from the classroom by name or ID
2. **Sort students** by average grade (highest first) before printing the report
3. **Save the report** to a `.txt` file using `File.WriteAllText()`
4. **Load students from a CSV file** - each line is `Name,Grade1,Grade2,...`
5. **Add multiple classrooms** and print a school-wide report comparing class averages
