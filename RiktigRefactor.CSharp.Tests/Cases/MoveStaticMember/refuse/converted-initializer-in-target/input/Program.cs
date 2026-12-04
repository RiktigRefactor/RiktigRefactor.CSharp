using System;

struct Money
{
    public int Amount;

    public static implicit operator Money(int amount)
    {
        Console.WriteLine("converting " + amount);
        return new Money { Amount = amount };
    }
}

class Source
{
    public static int /*|*/Limit = 5;
}

class Target
{
    public static readonly Money Price = 7;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("start");
        Console.WriteLine(Source.Limit);
        Console.WriteLine("middle");
        Console.WriteLine(Target.Price.Amount);
    }
}
