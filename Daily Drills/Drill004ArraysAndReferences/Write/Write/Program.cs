namespace Write;

class Program
{
    static void Main(string[] args)
    {
        int[] scores = new int[3];

        Console.WriteLine("Enter Scores:");
        for (int i = 0; i < scores.Length; i++)
        {
            scores[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.Write("Original Scores: ");
        foreach (var score in scores)
        {
            Console.Write($"{score}, ");
        }

        Console.WriteLine();
        AddAmount(scores, 2);
        
        Console.Write("New Scores: ");
        foreach (var score in scores)
        {
            Console.Write($"{score}, ");
        }
    }

    static void AddAmount(int[] values, int amount)
    {
        for (int i = 0; i < values.Length; i++)
        {
            values[i] += amount;
        }
    }
}