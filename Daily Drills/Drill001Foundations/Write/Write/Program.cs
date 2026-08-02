namespace Write;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter an integer: ");
        int number = Convert.ToInt32(Console.ReadLine());
        if (number > 0)
        {
            if (number % 2 == 0)
            {
                Console.WriteLine("Positive even.");
            }
            else
            {
                Console.WriteLine("Positive Odd.");
            }
        }
        else if (number == 0)
        {
            Console.WriteLine("Zero.");
        }
        else
        {
            Console.WriteLine("Negative.");
        }
        
    }
}