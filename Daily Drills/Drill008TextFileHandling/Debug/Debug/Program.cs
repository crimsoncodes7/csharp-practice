namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        string path = "names.txt";

        string[] names =
        {
            "Aiko",
            "Ren",
            "Mina"
        };
        
        File.WriteAllLines(path, names); // Replace the loop with WriteAllLines so it's not being overwritten each time,
                                         // then pass it the entire array.

        string[] savedNames = File.ReadAllLines(path);

        foreach (string name in savedNames)
        {
            Console.WriteLine(name);
        }
    }
}