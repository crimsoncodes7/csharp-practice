namespace Write;

class Program
{
    static void Main(string[] args)
    {
        List<string> games = new List<string>
        {
            "Celeste",
            "Undertale",
            "Hollow Knight",
            "Omori"
        };
        
        Console.Write("Search: ");
        int indexFound = FindIndex(games, Console.ReadLine().ToLower());
        Console.WriteLine(indexFound == -1 ? "Game wasn't found." : $"Found at index {indexFound}");
    }

    static int FindIndex(List<string> values, string target)
    {
        int count = 0;
        foreach (var value in values)
        {
            if (value.ToLower() == target) return count;
            count++;
        }
        return -1;
    }
}