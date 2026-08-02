namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        List<int> numbers = new List<int>
        {
            4, -2, -5, 7, -1, 9
        };

        for (int i = numbers.Count - 1; i >= 0; i--)
        {
            if (numbers[i] < 0)
            {
                numbers.RemoveAt(i);
            }
        }

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}