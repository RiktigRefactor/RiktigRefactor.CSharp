using System;
using System.Collections.Generic;
/*|*/using System.Text;

class Trace
{
    public static readonly List<string> Log = new();

    public static int Step(string name)
    {
        Log.Add(name);
        return Log.Count;
    }
}

class Program
{
    static void Main()
    {
        Trace.Log.Clear();
        var first = Trace.Step("first");
        var second = Trace.Step("second");
        if (string.Join(",", Trace.Log) != "first,second" || first + second != 3)
        {
            throw new Exception("Expected the steps to run in order.");
        }
    }
}
