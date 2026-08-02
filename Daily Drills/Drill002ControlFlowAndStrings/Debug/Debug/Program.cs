namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter your full name: ");
        string fullName = Console.ReadLine();

        int spacePosition = fullName.IndexOf(' '); // Missing semi-colon

        string firstName = fullName.Substring(0, spacePosition);
        string surname = fullName.Substring(spacePosition);

        Console.WriteLine($"First name: {firstName}"); // Incorrect capitalisation should be camelCase
        Console.WriteLine($"Surname: {surname}");
    }
}