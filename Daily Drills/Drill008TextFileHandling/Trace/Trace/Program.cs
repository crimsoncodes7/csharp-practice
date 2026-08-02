namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        string path = "notes.txt";

        File.WriteAllText(path, "First");

        File.AppendAllText(path, "\nSecond");
        File.AppendAllText(path, "\nThird");

        string contents = File.ReadAllText(path);

        Console.WriteLine(contents);
        Console.WriteLine(File.Exists(path));
    }
}