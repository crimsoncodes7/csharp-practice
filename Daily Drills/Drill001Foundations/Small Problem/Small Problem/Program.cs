namespace Small_Problem;

class Program
{
    static void Main(string[] args)
    {
        int n;
        do
        {
            Console.Write("Enter a positive integer: ");
            n = Convert.ToInt32(Console.ReadLine());
        } while (n < 1);

        int sum = 0;
        for (int i = 0; i <= n; i++)
        {
            sum += i;
        }

        Console.WriteLine($"Total: {sum}");
        
    }
}