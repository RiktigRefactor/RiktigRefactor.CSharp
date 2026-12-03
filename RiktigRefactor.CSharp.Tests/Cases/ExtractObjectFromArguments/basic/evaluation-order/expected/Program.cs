using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static int Combine(Triple triple)
    {
        Log.Add("body");
        return triple.First * 100 + triple.Second * 10 + triple.Third;
    }

    static void Main()
    {
        Check(Combine(new Triple(Trace("one", 1), Trace("two", 2), Trace("three", 3))), 123, "one,two,three,body");
        Log.Clear();
        Check(Combine(new Triple(Third: Trace("c", 3), Second: Trace("b", 2), First: Trace("a", 1))), 123, "c,b,a,body");
    }

    static void Check(int actual, int expected, string expectedTrace)
    {
        var trace = string.Join(",", Log);
        if (actual != expected || trace != expectedTrace)
        {
            throw new System.Exception($"Expected {expected} and {expectedTrace} but got {actual} and {trace}.");
        }
    }
}

public record Triple(int First, int Second, int Third);
