namespace Write;

class Program
{
    static void Main(string[] args)
    {
        Temperature temperature = new Temperature(100);

        Console.WriteLine(temperature.Celsius);
        Console.WriteLine(temperature.Fahrenheit);

        temperature.Celsius = -300;
        Console.WriteLine(temperature.Celsius);
    }

    class Temperature
    {
        private double celsius;

        public Temperature(double celsius)
        {
            Celsius = celsius;
        }
        public double Celsius
        {
            get => celsius;
            set
            {
                if (value >= -273.15) celsius = value;
            }
        }

        public double Fahrenheit => celsius * 9 / 5 + 32;
    }
}