namespace Write;

class Program
{
    static void Main(string[] args)
    {
        bool validInput;
        int number;
        do
        {
            Console.Write("Enter a mark between 0 and 100: ");
            validInput = int.TryParse(Console.ReadLine(), out number);
        } while (!validInput || number < 0 || number > 100);

        Console.WriteLine($"Valid mark: {number}");
    }
}