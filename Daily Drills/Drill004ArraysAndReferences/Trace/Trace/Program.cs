namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 4, 7, 2 };

        ChangeFirst(numbers);

        Console.WriteLine($"Outside method: {numbers[0]}");
    }
    
    static void ChangeFirst(int[] values)
    {
        values[0] = 99;
        Console.WriteLine($"Inside method: {values[0]}");
    }
    
}