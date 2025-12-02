using System;

public class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }

    public double Area => Width * Height;

    public double Diagonal() => Math.Sqrt(Width * Width + Height * Height);

    public double Perimeter() => 2 * (Width + Height);

    public override string ToString() =>
        $"W={Width}, H={Height}, Area={Area}, Perimeter={Perimeter():F2}";
}

public class Program
{
    public static void Main()
    {
        var rect = new Rectangle { Width = 4.5, Height = 2.0 };
        Console.WriteLine(rect.ToString());
        Console.WriteLine($"Diagonal: {rect.Diagonal():F2}");
    }
}
