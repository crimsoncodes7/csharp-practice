namespace Write;

class Program
{
    static void Main(string[] args)
    {
        int[,] numbers =
        {
            { 3, 5, 7 },
            { 2, 4, 6 }
        };
        
        Console.WriteLine($"Total: {CalculateTotal(numbers)}");
        
        int[,] single =
        {
            { 9 }
        };
        Console.WriteLine($"Total: {CalculateTotal(single)}");
    }

    static int CalculateTotal(int[,] values)
    {
        int sum = 0;
        for (int i = 0; i < values.GetLength(0); i++)
        {
            for (int j = 0; j < values.GetLength(1); j++)
            {
                sum += values[i, j];
            }
        }
        return sum;
    }
}