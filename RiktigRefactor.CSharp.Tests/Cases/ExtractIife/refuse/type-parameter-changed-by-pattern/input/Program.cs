using System;

interface ICounter
{
    int Next { get; }

    int Count { get; }
}

struct Counter : ICounter
{
    public int Count { get; private set; }

    public int Next => ++Count;
}

class Program
{
    static void Check<T>(T counter)
        where T : ICounter
    {
        bool isFirst = /*[*/counter is { Next: 1 }/*]*/;
        Console.WriteLine(isFirst);
        Console.WriteLine(counter.Count);
    }

    static void Main() => Check(new Counter());
}
