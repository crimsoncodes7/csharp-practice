namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 4, 7, 2, 9 };

        int total = 0;

        for (int i = 0; i < numbers.Length; i++) // = would be indexoutofrangeexception
        {
            Console.WriteLine(numbers[i]); //Should be square brackets, not parenthesis
            total += numbers[i]; // Wasn't adding, just assigning to most recent. 
        }

        Console.WriteLine($"Total: {total}"); // Wasn't initialised
    }
}