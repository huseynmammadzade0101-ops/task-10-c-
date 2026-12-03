using System.Linq;
using System;

namespace ConsoleApp15

{
    public interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);

    };

    public interface IOutput2
    {
        void ShowEven();
        void ShowOdd();

    };


    public interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);


    }

    public class Array : ICalc, IOutput2, ICalc2
    {
        private int[] numbers;
        public Array(int[] numbers)
        {
            this.numbers = numbers;
        }

        public int Less(int valueToCompare)
        {
            int count = 0;

            foreach (int number in numbers)
            {
                if (number < valueToCompare)
                {
                    count++;

                }

            }
            return count;

        }

        public int Greater(int valueToCompare)
        {
            int count = 0;
            foreach (int number in numbers)
            {
                if (number > valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }



        public void ShowEven()
        {
            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine(number + " ");
                }
            }
            Console.WriteLine();
        }



        public void ShowOdd()
        {
            Console.WriteLine("Odd numbers:");
            foreach (int number in numbers)
            {
                if (number % 2 != 0)
                {
                    Console.Write(number + " ");
                }
            }
            Console.WriteLine();
        }


        public int CountDistinct()
        {
            return numbers.Distinct().Count();
        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;
            foreach (int number in numbers)
            {
                if (number == valueToCompare)
                {
                    count++;
                }
            }
            return count;

        }




    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Array arr = new Array(new int[] { 2, 5, 8, 5, 3, 15, 2, 7 });


            Console.WriteLine("Less: " + arr.Less(5));
            Console.WriteLine("Greater: " + arr.Greater(5));


            Console.Write("Even: ");
            arr.ShowEven();

            Console.Write("Odd: ");
            arr.ShowOdd();

            Console.WriteLine("Distinct: " + arr.CountDistinct());
            Console.WriteLine("Equal: " + arr.EqualToValue(5));




        }
    }
}
