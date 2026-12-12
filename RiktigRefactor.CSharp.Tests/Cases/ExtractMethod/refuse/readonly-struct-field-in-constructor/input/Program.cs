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
        if (first != 1 || counter.Count != 1)
        {
            throw new Exception("Expected first 1 and Count 1 but was " + first + " and " + counter.Count);
        }
    }

    static void Main() => new Program();
}
