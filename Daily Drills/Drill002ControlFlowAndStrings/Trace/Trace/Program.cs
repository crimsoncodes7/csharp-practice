namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        int number = 3;

        while (number <= 10)
        {
            if (number % 2 == 0 || number == 3)
            {
                Console.WriteLine($"{number}: accepted");
            }
            else
            {
                Console.WriteLine($"{number}: rejected");
            }

            number += 2;
        }
    }
}