namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        List<string> names = new List<string>
        {
            "Aiko",
            "Ren",
            "Mina"
        };
        

        names.Add("Sora");
        names.Remove("Ren");
        names.Remove("Kai");
        names.Insert(1, "Yuki");

        Console.WriteLine(names.Count);
        Console.WriteLine(names[0]);
        Console.WriteLine(names[1]);
        Console.WriteLine(names[2]);
        Console.WriteLine(names[3]);
    }
}