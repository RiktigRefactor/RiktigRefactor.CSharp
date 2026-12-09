using System;
using System.Collections.Generic;

struct Money
{
    public int Amount;

    public static implicit operator Money(int amount)
    {
        Console.WriteLine("converting " + amount);
        Program.Trace.Add("converting " + amount);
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
    public static List<string> Trace = new();

    static void Main()
    {
        Console.WriteLine("start");
        Trace.Add("start");
        Target.Uses = 3;
        Console.WriteLine(Target.Uses);
        Trace.Add("uses");
        Console.WriteLine("middle");
        Trace.Add("middle");
        Console.WriteLine(Source.Price.Amount);
        Trace.Add("amount");
        if (string.Join("|", Trace) != "start|uses|middle|converting 5|amount")
            throw new Exception("initialization order changed: " + string.Join("|", Trace));
    }
}
