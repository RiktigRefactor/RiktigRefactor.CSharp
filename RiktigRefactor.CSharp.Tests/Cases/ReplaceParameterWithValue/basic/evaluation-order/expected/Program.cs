using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static int Combine(int first, int last)
    {
        int middle = 2;
        Log.Add("body");
        return first * 100 + middle * 10 + last;
    }

    static void Main()
    {
        Check(Combine(Trace("first", 1), Trace("last", 3)), 123, "first,last,body");
        Log.Clear();
        Check(Combine(Trace("a", 4), Trace("b", Trace("inner", 5))), 425, "a,inner,b,body");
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
