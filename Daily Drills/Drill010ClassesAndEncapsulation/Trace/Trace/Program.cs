namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        Player firstPlayer = new Player("Crimson", 10);
        Player secondPlayer = firstPlayer;

        secondPlayer.Score += 5;

        Console.WriteLine(firstPlayer.Score);
        Console.WriteLine(secondPlayer.Score);
    }
    
    class Player
    {
        public string Name;
        public int Score;

        public Player(string name, int score)
        {
            Name = name;
            Score = score;
        }
    }
}