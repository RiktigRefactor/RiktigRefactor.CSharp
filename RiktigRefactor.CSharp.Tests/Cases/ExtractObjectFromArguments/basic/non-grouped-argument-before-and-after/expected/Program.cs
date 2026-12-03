using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static int Mix(int before, Pair pair, int after)
    {
        Log.Add("body");
        return before * 1000 + pair.X * 100 + pair.Y * 10 + after;
    }

    static void Main()
    {
        Check(Mix(Trace("before", 1), new Pair(Trace("x", 2), Trace("y", 3)), Trace("after", 4)), 1234, "before,x,y,after,body");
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

public record Pair(int X, int Y);
