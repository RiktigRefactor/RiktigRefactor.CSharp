using System;

struct Counter
{
    public int Count;

    public int Next => ++Count;
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        bool isFirst = /*[*/counter is { Next: 1 }/*]*/;
        Console.WriteLine(isFirst);
        Console.WriteLine(counter.Count);
    }
}
