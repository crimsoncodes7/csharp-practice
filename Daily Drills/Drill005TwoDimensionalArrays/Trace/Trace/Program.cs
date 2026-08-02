namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        int[,] grid =
        {
            { 2, 4, 6 },
            { 8, 10, 12 }
        };

        Console.WriteLine(grid[0, 1]);
        Console.WriteLine(grid[1, 2]);
        Console.WriteLine(grid.GetLength(0));
        Console.WriteLine(grid.GetLength(1));
        Console.WriteLine(grid.Length);
    }
}