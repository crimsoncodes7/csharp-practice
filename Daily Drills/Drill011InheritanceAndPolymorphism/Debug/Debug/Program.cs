namespace Debug;

class Program
{
    static void Main(string[] args)
    {
        Employee employee = new Employee("Crimson", 30000);

        Console.WriteLine(employee.Name);
        Console.WriteLine(employee.Salary);
    }
    
    class Person
    {
        public string Name { get; }

        public Person(string name)
        {
            Name = name;
        }
    }

    class Employee : Person
    {
        public double Salary { get; }

        public Employee(string name, double salary) : base(name) // Needed to pass name to parent class.
        {
            Salary = salary;
        }
    }

}