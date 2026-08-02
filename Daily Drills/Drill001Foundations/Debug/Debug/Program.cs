namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter your age: "); // Missing semi-colon
        int age = Convert.ToInt32(Console.ReadLine()); // should be an integer

        if (age >= 18) // Missing Brackets
        {
            Console.WriteLine("Adult"); // Missing Comma
        }
        else
        {
            Console.WriteLine("Under 18");
        }
    }
}