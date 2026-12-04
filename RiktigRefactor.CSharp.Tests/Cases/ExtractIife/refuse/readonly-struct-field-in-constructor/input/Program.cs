using System;

struct Counter
{
    public int Count;

    public int Increment() => ++Count;
}

class Program
{
    readonly Counter counter;

    Program()
    {
        int first = /*[*/counter.Increment()/*]*/;
        Console.WriteLine(first);
        Console.WriteLine(counter.Count);
    }

    static void Main() => new Program();
}
