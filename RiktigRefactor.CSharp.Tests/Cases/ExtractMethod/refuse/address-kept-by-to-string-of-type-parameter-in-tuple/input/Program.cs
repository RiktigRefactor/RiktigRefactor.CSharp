using System;

interface ICounter { void Keep(); }

public struct Counter : ICounter
{
    static unsafe Counter* saved;
    public int Count;

    public unsafe void Keep()
    {
        fixed (Counter* self = &this)
            saved = self;
    }

    public override string ToString()
    {
        Keep();
        return "counter";
    }

    public static unsafe void SetThroughPointer() => saved->Count = 99;
}

class Program
{
    static void Main()
    {
        int count = CountAfter(new Counter { Count = 1 }, Counter.SetThroughPointer, counter => counter.Count);
        Console.WriteLine(count);
        if (count != 99)
            throw new Exception("write through pointer not seen: " + count);
    }

    static int CountAfter<T>(T counter, Action change, Func<T, int> count)
    {
        var pair = (counter, 1);
        Console.WriteLine(pair.ToString());
        /*[*/change();
        int result = count(pair.counter);/*]*/
        return result;
    }
}
