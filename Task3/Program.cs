using System;

namespace Task3Demo
{
    public delegate int Calculate(int a, int b);
    public delegate double DiscountStrategy(double price);

    class Program
    {
        static int Add(int a, int b) => a + b;
        static int Subtract(int a, int b) => a - b;

        static double FestivalDiscount(double price) => price * 0.80;
        static double SeasonalDiscount(double price) => price * 0.90;
        static double NoDiscount(double price) => price;

        static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);

        static void Main(string[] args)
        {
            Calculate c1 = Add;
            Console.WriteLine(c1(10, 5));

            Calculate c2 = Subtract;
            Console.WriteLine(c2(10, 5));

            double price = 2000;
            Console.WriteLine(CalculateFinalPrice(price, FestivalDiscount));
            Console.WriteLine(CalculateFinalPrice(price, SeasonalDiscount));
            Console.WriteLine(CalculateFinalPrice(price, NoDiscount));

            Console.WriteLine(CalculateFinalPrice(price, p => p * 0.70));
        }
    }
}