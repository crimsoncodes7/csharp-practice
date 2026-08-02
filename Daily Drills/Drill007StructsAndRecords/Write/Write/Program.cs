namespace Write;

class Program
{
    struct Student
    {
        public string Name;
        public int Mark;
    
        public Student(string name, int mark)
        {
            Name = name;
            Mark = mark;
        }
    }
    
    static void Main(string[] args)
    {
        Student[] students = new Student[4]
        {
            new Student("Aiko", 78),
            new Student("Ren", 64),
            new Student("Mina", 85),
            new Student("Sora", 49)
        };
        
        PrintStudents(students);
        
        Console.WriteLine($"Mean: {CalculateMean(students):F2}");
        
        Student bestStudent = FindHighest(students);
        Console.WriteLine($"Highest: {bestStudent.Name} with {bestStudent.Mark}");
    }

    static void PrintStudents(Student[] students)
    {
        foreach (var student in students)
        {
            Console.WriteLine($"{student.Name}: {student.Mark}");
        }
    }

    static double CalculateMean(Student[] students)
    {
        int totalMarks = 0;
        foreach (var student in students)
        {
            totalMarks += student.Mark;
        }

        return (double)totalMarks / students.Length;
    }

    static Student FindHighest(Student[] students)
    {
        int highestMark = students[0].Mark;
        int index = 0;
        for (int i = 0; i < students.Length; i++)
        {
            if (highestMark < students[i].Mark)
            {
                highestMark = students[i].Mark;
                index = i;
            }
        }

        return students[index];
    }
}