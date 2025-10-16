internal class Programs
{
    private static void Main(string[] args)
    {
        Rectangle rect = new Rectangle
        {
            Width = 10,
            Height = 5,
            Position = new Point { X = 0, Y = 0 }
        };
        Point point1 = new Point { X = 15, Y = 15 };
        Point point2 = new Point { X = 5, Y = 5 };
        Point point3 = new Point { X = 25, Y = 20 };

        Console.WriteLine($"Площадь: {rect.CalculateArea()}");
        Console.WriteLine($"Периметр: {rect.CalculatePerimeter()}");

        Console.WriteLine($"\nТочка ({point1.X}, {point1.Y}) находится внутри: {rect.ContainsPoint(point1)}");
        Console.WriteLine($"Точка ({point2.X}, {point2.Y}) находится внутри: {rect.ContainsPoint(point2)}");
        Console.WriteLine($"Точка ({point3.X}, {point3.Y}) находится внутри: {rect.ContainsPoint(point3)}");
    }
}

struct Point
{
    public int X;
    public int Y;
}

struct Rectangle
{
    public int Width;
    public int Height;
    public Point Position;

    public int CalculateArea()
    {
        return Width * Height;
    }

    public int CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }

    public bool ContainsPoint(Point point)
    {
        bool isInside = point.X >= Position.X &&
                        point.X <= Position.X + Width &&
                        point.Y >= Position.Y &&
                        point.Y <= Position.Y + Height;
        return isInside;
    }
}