using System;

struct Counter
{
    public int Count;

    public int Length => ++Count;
    
    public int this[int index] => index;
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        int last = /*[*/counter[^1] + 1/*]*/;
        Console.WriteLine(last);
        Console.WriteLine(counter.Count);
    }
}
