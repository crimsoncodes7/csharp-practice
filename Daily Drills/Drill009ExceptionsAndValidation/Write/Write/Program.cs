namespace Write;

class Program
{
    static void Main(string[] args)
    {
        string path = "existing.txt";
        File.WriteAllText(path, "Hello World.");
        PrintFileContents(path);

    }

    static void PrintFileContents(string path)
    {
        try
        {
            string[] content = File.ReadAllLines(path);

            foreach (var line in content)
            {
                Console.WriteLine(line);
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found");
        }
        finally
        {
            Console.WriteLine("Read attempt finished.");
        }
    }
}