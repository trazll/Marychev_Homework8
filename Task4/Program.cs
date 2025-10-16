using System;

namespace Program
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            global::System.Console.WriteLine("Hello"); // конфликт возникал из-за пространств имен и неправильного разрешения
        }
    }
    public class System
    {
        public static void WriteLine(string message)
        {
            Console.WriteLine($"{message}");
        }
    }
}