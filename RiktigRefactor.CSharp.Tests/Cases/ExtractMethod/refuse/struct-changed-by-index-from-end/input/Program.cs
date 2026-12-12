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
        if (last != 1 || counter.Count != 1) throw new Exception("Index from end must call Length once on the original counter.");
    }
}
