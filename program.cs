namespace ConsoleApp15
{
    public abstract class Device
    {
        public string Model { get; set; }
        public string Characteristics { get; set; }

        public Device(string model, string characteristics)
        {
            Model = model;
            Characteristics = characteristics;
        }

        public abstract void Sound();

        public abstract void Show();

        public abstract void Desc();
    }

    public class Kettle : Device
    {
        public Kettle(string model, string characteristics)
            : base(model, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Fuuuu");
        }

        public override void Show()
        {
            Console.WriteLine($"Kettle Model: {Model}");
        }

        public override void Desc()
        {
            Console.WriteLine($"Characteristics: {Characteristics}");
        }
    }

    public class Microwave : Device
    {
        public Microwave(string model, string characteristics)
            : base(model, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine("ck ck ");
        }

        public override void Show()
        {
            Console.WriteLine($"Microwave Model: {Model}");
        }

        public override void Desc()
        {
            Console.WriteLine($"Characteristics: {Characteristics}");
        }
    }

    public class Car : Device
    {
        public Car(string model, string characteristics)
            : base(model, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine("dgin dgin");
        }

        public override void Show()
        {
            Console.WriteLine($"Car Model: {Model}");
        }

        public override void Desc()
        {
            Console.WriteLine($"Characteristics: {Characteristics}");
        }
    }

    public class Steamboat : Device
    {
        public Steamboat(string model, string characteristics)
            : base(model, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Choo Choo");
        }

        public override void Show()
        {
            Console.WriteLine($"Steamboat Model: {Model}");
        }

        public override void Desc()
        {
            Console.WriteLine($"Characteristics: {Characteristics}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Kettle kettle = new Kettle("Bosch", "2000W, 1.7L");
            Microwave microwave = new Microwave("Samsung", "800W, 20L");
            Car car = new Car("BMW", "3.0 Engine, Automatic");
            Steamboat steamboat = new Steamboat("Titanic", "Steam Engine");

            kettle.Show();
            kettle.Desc();
            kettle.Sound();

            microwave.Show();
            microwave.Desc();
            microwave.Sound();

            car.Show();
            car.Desc();
            car.Sound();

            steamboat.Show();
            steamboat.Desc();
            steamboat.Sound();
        }
    }
}