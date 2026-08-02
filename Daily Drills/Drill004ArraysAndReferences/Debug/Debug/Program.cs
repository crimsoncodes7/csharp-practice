namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 3, 5, 8 };

        DoubleValues(numbers);

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
    
    static void DoubleValues(int[] values)
    { // Index should start at 0, to not miss the first value.
        for (int i = 0; i < values.Length; i++) // <= Causes IndexOutOfRangeException, 3 values but index is up to 2.
        {
            values[i] *= 2; // Redundancy - can be shortened. 
        }
    }
}