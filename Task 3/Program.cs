internal class Program
{
    private static void Main(string[] args)
    {
        ValueChecker checker = new ValueChecker();

        checker.CheckType(1);
        checker.CheckType(3.14);
        checker.CheckType(true);
        checker.CheckType("Hello");
        checker.CheckType(new object());
        checker.CheckType(new int[5]); 
    }
}

class ValueChecker
{
    public void CheckType(object input)
    {
        if (input is ValueType)
        {
            Console.WriteLine($"{input} Значимый тип: {input.GetType().Name}");
        }
        else
        {
            Console.WriteLine($"{input} Ссылочный тип: {input.GetType().Name}");
        }

        Type inputType = input.GetType();
        if (inputType.IsValueType)
        {
            Console.WriteLine($"{input} Значимы тип: {inputType.Name}");
        }
        else
        {
            Console.WriteLine($"{input} Ссылочный тип: {inputType.Name}");
        }
    }
}