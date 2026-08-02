namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("First number: ");
            int first = Convert.ToInt32(Console.ReadLine());

            Console.Write("Second number: ");
            int second = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Result: {first / second}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Input must be an integer");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
    }
}