namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        int[] scores = { 72, 85, 41, 68, 90, 56 };
        int[] negatives = { -8, -3, -12 };
        Console.WriteLine($"Total: {CalculateTotal(scores)}");
        Console.WriteLine($"Mean: {CalculateMean(scores):F2}");
        Console.WriteLine($"Highest: {FindHighest(negatives)}");
        Console.Write("Search for score: ");
        Console.WriteLine($"Score {(Contains(scores,Convert.ToInt32(Console.ReadLine())) ? "Found" : "Not Found")}");
    }

    static int CalculateTotal(int[] values)
    {
        int sum = 0;
        foreach (var value in values)
        {
            sum += value;
        }
        return sum;
    }

    static double CalculateMean(int[] values)
    {
        int sum = CalculateTotal(values);
        double mean = (double)sum / values.Length;
        return mean;
    }

    static int FindHighest(int[] values)
    {
        int max = values[0];
        foreach (var value in values)
        {
            if (value > max) max = value;
        }
        return max;
    }

    static bool Contains(int[] values, int target)
    {
        foreach (var value in values)
        {
            if (target == value) return true;
        }
        return false;
    }
}