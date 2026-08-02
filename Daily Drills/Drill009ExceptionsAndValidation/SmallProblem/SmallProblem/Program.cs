namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        string path = "scores.txt";
        List<int> validScores = new List<int>();
        
        string[] scores =
        {
            "72",
            "85",
            "hello",
            "41",
            "-3",
            "90",
        };

        File.WriteAllLines(path, scores);

        validScores = LoadValidScores("missing.txt");
        
        Console.Write("Valid Scores: ");
        for (int i = 0; i < validScores.Count; i++)
        {
            Console.Write(validScores[i]);

            if (i < validScores.Count - 1)
            {
                Console.Write(", ");
            }
        }

        Console.WriteLine();
        Console.Write($"Mean: {CalculateMean(validScores):F2}");
        

    }

    static List<int> LoadValidScores(string path)
    {
        try
        {
            List<int> validScores = new List<int>();
            string[] scores = File.ReadAllLines(path);
            bool isValidScore;
            int score;
            foreach (var value in scores)
            {
                isValidScore = int.TryParse(value, out score);
                if (isValidScore && score >= 0 && score <= 100)
                {
                    validScores.Add(score);
                }
            }

            return validScores;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found.");
            return new List<int>();
        }
    }

    static double CalculateMean(List<int> scores)
    {
        if (scores.Count == 0) return 0;
        int sum = 0;
        foreach (var score in scores)
        {
            sum += score;
        }

        double average = (double)sum / scores.Count;
        return average;
    } 
}