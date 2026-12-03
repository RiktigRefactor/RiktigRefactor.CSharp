using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static int /*|*/Combine(int first, int second, int third)
    {
        Log.Add("body");
        return first * 100 + second * 10 + third;
    }

    static void Main()
    {
        Check(Combine(Trace("one", 1), Trace("two", 2), Trace("three", 3)), 123, "one,two,three,body");
        Log.Clear();
        Check(Combine(third: Trace("c", 3), second: Trace("b", 2), first: Trace("a", 1)), 123, "c,b,a,body");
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
