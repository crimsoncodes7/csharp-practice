namespace Trace;

class Program
{
    private int yellow;
    
    static void Main(string[] args)
    {
        int score = 10;

        int updatedScore = Increase(score, 4);

        Console.WriteLine($"Score: {score}");
        Console.WriteLine($"Updated: {updatedScore}");
    }
    
    static int Increase(int number, int amount)
    {
        number += amount;
        Console.WriteLine($"Inside: {number}");
        return number;
    }
}