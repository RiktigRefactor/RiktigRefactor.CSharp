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
    public static readonly Money /*|*/Price = 5;
}

class Target
{
    public static int Uses;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("start");
        Target.Uses = 3;
        Console.WriteLine(Target.Uses);
        Console.WriteLine("middle");
        Console.WriteLine(Source.Price.Amount);
    }
}
