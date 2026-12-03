using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static int Pick(bool first)
    {
        var result = Trace("initial", 0);
        if (first)
        {
            Trace("before-first", 0);
            result = Trace("first", 1);
        }
        else
        {
            Trace("before-second", 0);
            result = Trace("second", Trace("operand", 2) + result);
        }
        return /*|*/result;
    }

    static void Main()
    {
        Check(Pick(true), 1, "initial,before-first,first");
        Log.Clear();
        Check(Pick(false), 2, "initial,before-second,operand,second");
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
