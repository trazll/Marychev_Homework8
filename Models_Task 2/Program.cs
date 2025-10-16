using MyApp.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        User user = new User
        {
            Name = "Eugeune",
            Email = "asd@gmail.com",
            IsActive = true
        };
        Console.WriteLine($"Имя: {user.Name}\nEmail: {user.Email}\nАктивен: {user.IsActive}");
    }
}

namespace MyApp.Models
{
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}