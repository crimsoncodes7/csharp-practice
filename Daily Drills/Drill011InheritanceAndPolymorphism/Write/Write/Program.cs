namespace Write;

class Program
{
    static void Main(string[] args)
    {
        Shape[] shapes =
        {
            new Rectangle(-2, 4),
            new Circle(-1)
        };

        foreach (var shape in shapes)
        {
            Console.WriteLine($"{shape.CalculateArea():F2}");
        }
    }

    abstract class Shape
    {
        public abstract double CalculateArea();
    }

    class Rectangle : Shape
    {
        private double height;
        private double width;

        public Rectangle(double height, double width)
        {
            if (height < 0) height = 0;
            this.height = height;
            if (width < 0) width = 0;
            this.width = width;
        }
        
        public override double CalculateArea()
        {
            double area = height * width;
            return area;
        }
    }

    class Circle : Shape
    {
        private double radius;

        public Circle(double radius)
        {
            if (radius < 0) radius = 0;
            this.radius = radius;
        }
        
        public override double CalculateArea()
        {
            double area = Math.PI * Math.Pow(radius, 2);
            return area;
        }
    }
}