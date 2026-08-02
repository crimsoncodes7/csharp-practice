namespace Write;

class Program
{
    static void Main(string[] args)
    {
        int mark;
        bool validInput;
        do
        {
            Console.Write("Enter mark: ");
            validInput = int.TryParse(Console.ReadLine(), out mark);
        } while (!validInput || mark < 0 || mark > 100);

        string grade = GetGrade(mark);
        Console.WriteLine($"Grade: {grade}");
    }

    static string GetGrade(int mark)
    {
        switch (mark)
        {
            case >= 80:
                return "A";
            case >= 70:
                return "B";
            case >= 60:
                return "C";
            case >= 50:
                return "D";
            case >= 40:
                return "E";
            default:
                return "U";
        }
    }
}