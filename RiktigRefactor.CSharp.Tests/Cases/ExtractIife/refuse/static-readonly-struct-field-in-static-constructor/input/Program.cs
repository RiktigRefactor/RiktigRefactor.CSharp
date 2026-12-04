using System;

struct Counter
{
    public int Count;

    public int Increment() => ++Count;
}

class Program
{
    static readonly Counter counter;

    static Program()
    {
        int first = /*[*/counter.Increment()/*]*/;
        Console.WriteLine(first);
        Console.WriteLine(counter.Count);
    }

    static void Main()
    {
    }
}
