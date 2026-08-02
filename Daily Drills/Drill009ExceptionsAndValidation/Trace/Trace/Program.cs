namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a number: ");

        try
        {
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Double: {number * 2}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid number format");
        }
        finally
        {
            Console.WriteLine("Finished");
        }
    }
}