namespace Write;

class Program
{
    static void Main(string[] args)
    {
        Player aiko = new Player("Aiko", 25);
        Player ren = new Player("Ren", 18);
        Player mina = new Player("Mina", 31);

        Team team = new Team("Crimson Comets");
        
        Console.WriteLine(team.AddPlayer(aiko) ? "Player added" : "Player already exists.");
        Console.WriteLine(team.AddPlayer(ren) ? "Player added" : "Player already exists.");
        Console.WriteLine(team.AddPlayer(mina) ? "Player added" : "Player already exists.");
        Player firstAiko = new Player("Aiko", 25);
        Player secondAiko = new Player("Aiko", 50);

        Console.WriteLine(team.AddPlayer(firstAiko) ? "Player added" : "Player already exists.");
        Console.WriteLine(team.AddPlayer(firstAiko) ? "Player added" : "Player already exists.");
        Console.WriteLine(team.AddPlayer(secondAiko) ? "Player added" : "Player already exists.");
        
        Console.WriteLine();

        Console.WriteLine($"Team: {team.Name}");
        
        foreach (var player in team.Players)
        {
            Console.WriteLine($"{player.Name}: {player.Score}");
        }

        Console.WriteLine($"Total score: {team.CalculateTotalScore()}");
        Player? highestScorer = team.FindHighestScorer();

        Console.WriteLine(highestScorer is null
                ? "No players"
                : $"Highest: {highestScorer.Name}"
        );
    }
}

class Player
{
    public string Name { get; }
    public int Score { get;  }

    public Player(string name, int score)
    {
        Name = name;
        Score = score;
    }
}

class Team
{
    public string Name { get; }
    public List<Player> Players { get; }

    public Team(string name)
    {
        Name = name;
        Players = new List<Player>();
    }

    public bool AddPlayer(Player player)
    {
        foreach (Player existingPlayer in Players)
        {
            if (ReferenceEquals(existingPlayer, player))
            {
                return false;
            }
        }

        Players.Add(player);
        return true;
    }

    public int CalculateTotalScore()
    {
        int sum = 0;
        foreach (var player in Players)
        {
            sum += player.Score;
        }
        
        return sum;
    }

    public Player? FindHighestScorer()
    {
        if (Players.Count == 0)
        {
            return null;
        }

        Player highestScorer = Players[0];

        for (int i = 1; i < Players.Count; i++)
        {
            if (Players[i].Score > highestScorer.Score)
            {
                highestScorer = Players[i];
            }
        }

        return highestScorer;
    }
}