using System;

struct Counter
{
    public int Count;

    public void Deconstruct(out int next, out int zero)
    {
        next = ++Count;
        zero = 0;
    }
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        bool isFirst = /*[*/counter is (1, _)/*]*/;
        Console.WriteLine(isFirst);
        Console.WriteLine(counter.Count);
        if (!isFirst || counter.Count != 1)
            throw new Exception("Counter was " + counter.Count);
    }
}
