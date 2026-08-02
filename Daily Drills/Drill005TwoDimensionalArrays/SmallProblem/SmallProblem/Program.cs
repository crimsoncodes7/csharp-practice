namespace SmallProblem;

class Program
{
    static void Main(string[] args)
    {
        char[,] seats =
        {
            { 'A', 'A', 'X', 'A' },
            { 'X', 'A', 'X', 'A' },
            { 'A', 'A', 'A', 'X' }
        };
        PrintSeats(seats);
        Console.WriteLine($"Available Seats: {CountAvailable(seats)}");
        Console.WriteLine();

        int row;
        int column;
        do
        {
            Console.Write("Enter row: ");
            row = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter column: ");
            column = Convert.ToInt32(Console.ReadLine());
        } while (row < 0 || row > seats.GetLength(0) - 1 || column < 0 || column > seats.GetLength(1) - 1);

        Console.WriteLine(IsSeatAvailable(seats, row, column) ? "Available" : "Occupied");
    }

    static int CountAvailable(char[,] seats)
    {
        int count = 0;
        for (int i = 0; i < seats.GetLength(0); i++)
        {
            for (int j = 0; j < seats.GetLength(1); j++)
            {
                if (seats[i, j] == 'A') count++;
            }
        } 
        return count;
    }

    static bool IsSeatAvailable(char[,] seats, int row, int column)
    {
        return seats[row, column] == 'A';
    }

    static void PrintSeats(char[,] seats)
    {
        for (int i = 0; i < seats.GetLength(0); i++)
        {
            for (int j = 0; j < seats.GetLength(1); j++)
            {
                Console.Write($"{seats[i, j]} ");
            }
            Console.WriteLine();
        }
    }
}