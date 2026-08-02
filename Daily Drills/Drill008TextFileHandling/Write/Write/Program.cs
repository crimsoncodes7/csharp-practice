namespace Write;

class Program
{
    static void Main(string[] args)
    {
        string path = "scores.txt";

        string[] scores =
        {
            "72",
            "85",
            "27", // Previously 41
            "68",
            "90",
            "56"
        };

        File.WriteAllLines(path, scores);

        Console.WriteLine($"Total: {CalculateTotalFromFile(path)}");
    }

    static int CalculateTotalFromFile(string path)
    {
        string[] savedScores = File.ReadAllLines(path);
        int sum = 0;
        
        foreach (var score in savedScores)
        {
            sum += Convert.ToInt32(score);
        }

        return sum;
    }
}