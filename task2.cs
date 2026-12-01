namespace ConsoleApp14
{
    public abstract class Shape
    {
        public abstract double Area();

    }
    public class Rectangle : Shape
    {
        public double Height { get; set; }

        public double Width { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double Area()
        {
            return Width * Height;
        }

    }

    public class Circle : Shape
    {
        public double Radius { get; set; }
        public Circle(double radius)
        {
            Radius = radius;
        }
        public override double Area()
        {
            return π * Radius * Radius;
        }

    }


    public class RightTriangle : Shape
    {
        public double Base { get; set; }
        public double Height { get; set; }
        public RightTriangle(double baseValue, double height)
        {
            Base = baseValue;
            Height = height;
        }
        public override double Area()
        {
            return (Base * Height) / 2;
        }

    }

    public class Trapesium : Shape
    {
        public double A { get; set; }
        public double B { get; set; }
        public double Height { get; set; }
        public Trapezium(double a, double b, double height)
        {
            A = a;
            B = b;
            Height = height;
        }
        public override double Area()
        {
            return ((A + B) * Height) / 2;
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape[] shapes =
            {
                new Rectangle(7, 8),
                new Circle(4),
                new RightTriangle(7, 8),
                new Trapezium(7, 8, 6)
            };
            foreach (var shape in shapes)
            {
                Console.WriteLine($"Area: {shape.Area()}");
            }
        }
    }


}