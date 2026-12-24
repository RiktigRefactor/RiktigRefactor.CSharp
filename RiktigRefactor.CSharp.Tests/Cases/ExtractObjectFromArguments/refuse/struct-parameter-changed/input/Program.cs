using System;

public struct Counter
{
    public int Count;

    public void Bump() => Count++;
}

public class Program
{
    static int /*|*/Use(Counter counter, int extra)
    {
        counter.Bump();
        return counter.Count + extra;
    }

    public static void Main()
    {
        var total = Use(new Counter { Count = 10 }, 1);
        if (total != 12)
        {
            throw new Exception("total " + total);
        }
    }
}
