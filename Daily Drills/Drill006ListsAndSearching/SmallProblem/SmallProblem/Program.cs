namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        List<string> watchlist = new List<string>
        {
            "Frieren",
            "Steins;Gate",
            "Violet Evergarden"
        };
        
        PrintWatchlist(watchlist);

        Console.WriteLine();
        Console.Write("Title to add: ");
        string title = Console.ReadLine();
        Console.WriteLine(AddTitle(watchlist, title) ? $"{title} was added to watchlist" : "Title already exists.");
        
        Console.WriteLine();
        Console.Write("Title to remove: ");
        title = Console.ReadLine();
        Console.WriteLine(RemoveTitle(watchlist, title) ? $"{title} was removed from watchlist" : "Title wasn't found.");

        Console.WriteLine();
        Console.WriteLine("Final watchlist: ");
        PrintWatchlist(watchlist);
    }

    static void PrintWatchlist(List<string> watchlist)
    {
        int count = 1;
        foreach (var anime in watchlist)
        {
            Console.WriteLine($"{count}. {anime}");
            count++;
        }
    }

    static bool AddTitle(List<string> watchlist, string title)
    {
        if (ContainsTitle(watchlist, title)) return false;
        
        watchlist.Add(title);
        return true;
    }

    static bool RemoveTitle(List<string> watchlist, string title)
    {
        for (int i = 0; i < watchlist.Count; i++)
        {
            if (watchlist[i].Equals(
                    title,
                    StringComparison.OrdinalIgnoreCase))
            {
                watchlist.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    static bool ContainsTitle(List<string> watchlist, string title)
    {
        foreach (var anime in watchlist)
        {
            if (anime.ToLower() == title.ToLower()) return true;
        }
        return false;
    }
}