namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        Computer computer = new Computer("Study Mac", "M4");

        Console.WriteLine(computer.Name);
        Console.WriteLine(computer.Processor.Model);
    }
}

class Processor
{
    public string Model { get; }

    public Processor(string model)
    {
        Model = model;
    }
}

class Computer
{
    public string Name { get; }
    public Processor Processor { get; }

    public Computer(string name, string processorModel)
    {
        Name = name;
        Processor = new Processor(processorModel); // Processer needs to be created in th constructor and have the model passed in. 
    }
}
