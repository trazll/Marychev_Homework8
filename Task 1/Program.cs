internal class Program
{
    private static void Main(string[] args)
    {
        Car car1 = new Car
        {
            Brand = "Toyota",
            Model = "Camry",
            Year = 2020,
            Mileage = 50000
        };
        car1.PrintInfo();
        Car car2 = new Car
        {
            Brand = "Audi",
            Model = "A5",
            Year = 2010,
            Mileage = 150000
        };
        car2.PrintInfo();
    }
    class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    public void PrintInfo()
    {
        Console.WriteLine($"Марка: {Brand}, Модель: {Model}, Год: {Year}, Пробег: {Mileage} км");
    }
}
}