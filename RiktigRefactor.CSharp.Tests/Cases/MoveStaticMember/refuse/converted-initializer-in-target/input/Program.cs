using System;
using System.Collections.Generic;

static class Trace
{
    public static readonly List<string> Log = new();
}

struct Money
{
    public int Amount;

    public static implicit operator Money(int amount)
    {
        Console.WriteLine("converting " + amount);
        Trace.Log.Add("converting " + amount);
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
        Trace.Log.Add("start");
        Console.WriteLine(Source.Limit);
        Console.WriteLine("middle");
        Trace.Log.Add("middle");
        Console.WriteLine(Target.Price.Amount);
        var trace = string.Join(",", Trace.Log);
        if (trace != "start,middle,converting 7")
            throw new Exception("Unexpected initialization order: " + trace);
    }
}
