namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        Player first = new Player("Aiko");
        Player second = new Player("Ren");

        Console.WriteLine(first.Name);
        Console.WriteLine(second.Name);
        Console.WriteLine(Player.PlayerCount);
    }
    
    class Player
    {
        public static int PlayerCount { get; private set; }

        public string Name { get; }

        public Player(string name)
        {
            Name = name;
            PlayerCount++;
        }
    }
}