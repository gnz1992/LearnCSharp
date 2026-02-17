// See https://aka.ms/new-console-template for more information

Classroom classroom = new Classroom("Math 101");
classroom.AddStudent(new Student("gianni", 69));
classroom.AddStudent(new Student("alessandra", 77));
classroom.AddStudent(new Student("nico", 89));
classroom.AddStudent(new Student("nando", 99));

System.Console.WriteLine("welcome to " + classroom.Name);

System.Console.WriteLine(classroom.PrintSummary());
System.Console.WriteLine(classroom.GetTopStudent());
System.Console.WriteLine(classroom.ClassAvarage());



public class Student
{
    public Guid ID { get; } = new Guid();
    public string Name { get; }
    public List<double> Grades { get; } = new();

    public Student(string name, double grade)
    {
        Name = name;
        Grades.Add(grade);
    }


    public bool AddGrade(double grade)
    {
        if (grade >= 0 && grade <= 100)
        {
            Grades.Add(grade);
            return true;
        }
        return false;
    }

    public double CalculateAvarage() => Grades.Average();

    public double Highest() => Grades.Max();
    public double Lowest() => Grades.Min();

    public string CalculateGrade()
    {
        double avg = Grades.Average();
        
        if (avg >= 90 && avg <= 100)
        {
            return "A";
        }
        else if(avg >= 80 && avg <= 89)
        {
            return "B";
        }
        else if(avg >= 70 && avg <= 79)
        {
            return "C";
        }
        else if(avg >= 60 && avg <= 69)
        {
            return "B";
        }
        return "D";
    }

    public override string ToString() => $"{Name}, AVG: {CalculateGrade()}";
}

public class Classroom
{
    public string Name { get; set; }
    public List<Student> Students { get; } = new();

    public Classroom(string name)
    {
        Name = name;
    }

    public void AddStudent(Student student) => Students.Add(student);

    public Student FindStudent(string name) => Students.Find(s => s.Name == name);

    public string PrintSummary()
    {
        string output = "";
        foreach (var student in Students)
        {
            output += $"\n{student.Name} hast a avg grade of {student.CalculateGrade()}\n";
        }
        return output;
    }

    public Student GetTopStudent()
    {
        double grade = -100;
        Student top = null;

        foreach (var student in Students)
        {
            if (student.CalculateAvarage() > grade)
            {
                grade = student.CalculateAvarage();
                top = student;
            }
        }
        return top;
    }

    public double ClassAvarage()
    {
        return Students.Select(s => s.CalculateAvarage()).Average();
    }

}