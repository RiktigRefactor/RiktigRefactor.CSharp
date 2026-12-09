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
        if (!isFirst || counter.Count != 1)
            throw new Exception("The pattern must change the variable itself: " + isFirst + ", " + counter.Count);
    }
}
