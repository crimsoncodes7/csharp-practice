namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        int[] temperatures = { 12, 15, 9, 18, 21, 14 };
        PrintArray(temperatures, "Original");
        IncreaseAll(temperatures, 3);
        PrintArray(temperatures, "Modified");
        int count = CountAbove(temperatures, 17);
        Console.WriteLine ($"Amount above 17: {count}");
    }

    static void IncreaseAll(int[] values, int amount)
    {
        for (int i = 0; i < values.Length; i++)
        {
            values[i] += amount;
        }
    }

    static int CountAbove(int[] values, int threshold)
    {
        int count = 0;
        foreach (var value in values)
        {
            if (value > threshold) count++;
        }
        return count;
    }

    static void PrintArray(int[] values, string version)
    {
        Console.Write($"{version} Values: ");
        foreach (var value in values)
        {
            Console.Write($"{value}, ");
        }
        Console.WriteLine();
    }
}