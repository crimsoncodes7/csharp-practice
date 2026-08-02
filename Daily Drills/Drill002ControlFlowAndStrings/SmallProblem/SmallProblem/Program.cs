namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a word: ");
        string word = Console.ReadLine().ToLower();
        int count = 0;

        foreach (char c in word)
        {
            switch (c)
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                    count++;
                    break;
                default:
                    continue;
            }
        }

        Console.WriteLine($"Vowels: {count}");
    }
}