using System;

public delegate int Calculate(int a, int b);
public delegate double DiscountStrategy(double price);

class Program
{
   
    public static int Add(int a, int b) => a + b;

    public static int Subtract(int a, int b) => a - b;

  
    public static double FestivalDiscount(double price) => price * 0.80; // 20% off

    public static double SeasonalDiscount(double price) => price * 0.90; // 10% off

    public static double NoDiscount(double price) => price; // no discount

    
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }


    // MAIN PROGRAM
   
    static void Main(string[] args)
    {
        Calculate c1 = Add;
        Console.WriteLine("Add: " + c1(10, 5));

        Calculate c2 = Subtract;
        Console.WriteLine("Subtract: " + c2(10, 5));

      
        double price = 2000;

        Console.WriteLine("Festival: " + CalculateFinalPrice(price, FestivalDiscount));
        Console.WriteLine("Seasonal: " + CalculateFinalPrice(price, SeasonalDiscount));
        Console.WriteLine("No Discount: " + CalculateFinalPrice(price, NoDiscount));

   
        Console.WriteLine("Lambda 30%: " + CalculateFinalPrice(price, p => p * 0.70));
    }
}
