using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static int Combine(int first, int second)
    {
        return second * 10 + first;
    }

    static int Run()
    {
        int first = Trace("first", 1);
        int second = Trace("second", 2);
        return second * 10 + first;
    }

    static void Main()
    {
        var result = Run();
        var trace = string.Join(",", Log);
        if (result != 21 || trace != "first,second")
        {
            throw new System.Exception($"Expected 21 and first,second but got {result} and {trace}.");
        }
    }
}
