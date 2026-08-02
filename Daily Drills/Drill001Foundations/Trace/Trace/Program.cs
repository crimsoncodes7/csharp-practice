namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        int score = 17;
        int bonus = 5;

        score += bonus;
        Console.WriteLine(score);

        score /= 4;
        Console.WriteLine(score);

        double accurateScore = 22 / 4;
        Console.WriteLine(accurateScore);

        accurateScore = 22 / 4.0;
        Console.WriteLine(accurateScore);
    }
}