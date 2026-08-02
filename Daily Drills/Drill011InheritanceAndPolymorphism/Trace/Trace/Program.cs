namespace Trace;

class Program
{
    static void Main(string[] args)
    {
        Animal first = new Animal();
        Animal second = new Dog();
        Dog third = new Dog();

        first.Speak();
        second.Speak();
        third.Speak();
    }
    
    class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("Animal sound");
        }
    }

    class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Woof");
        }
    }
}