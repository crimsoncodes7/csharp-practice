namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        Account first = new Account("Crimson");
        Account second = new Account("Nova");
        Account third = new Account("Aiko");

        Console.WriteLine(first.Id);
        Console.WriteLine(second.Id);
        Console.WriteLine(third.Id);
    }
}

class Account
{
    public static int NextId = 1; // Needs to be static.

    public int Id { get; }
    public string Owner { get; }

    public Account(string owner)
    {
        Owner = owner;
        Id = NextId;
        NextId++;
    }
}
