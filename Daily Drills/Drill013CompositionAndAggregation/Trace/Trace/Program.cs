namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        Engine engine = new Engine(150);

        Car firstCar = new Car("Aster", engine);
        Car secondCar = new Car("Nova", engine);

        firstCar.Engine.Horsepower = 180;

        Console.WriteLine(firstCar.Engine.Horsepower);
        Console.WriteLine(secondCar.Engine.Horsepower);
    }
}

class Engine
{
    public int Horsepower { get; set; }

    public Engine(int horsepower)
    {
        Horsepower = horsepower;
    }
}

class Car
{
    public string Model { get; }
    public Engine Engine { get; }

    public Car(string model, Engine engine)
    {
        Model = model;
        Engine = engine;
    }
}
