namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        int[,] grid =
        {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };

        for (int row = 0; row < grid.GetLength(0); row++) // <= causes indexoutofrange
        {
            for (int column = 0; column < grid.GetLength(1); column++) // Should have dimension 1 for column
            {
                Console.WriteLine(grid[row, column]); // Needs to be other way round - causes indexoutofrange
            }
        }
    }
}