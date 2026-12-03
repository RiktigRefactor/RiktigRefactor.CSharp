using System.Collections.Generic;

class Program
{
    private const int Retries = 5;
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static int Sum(int first, int second, int third) => first + second + third;

    static void Main()
    {
        var sum = Sum(Trace("a", Retries), Trace("b", 2), Trace("c", Retries));
        if (sum != 12 || string.Join(",", Log) != "a,b,c")
        {
            throw new System.Exception($"Expected 12 and a,b,c but got {sum} and {string.Join(",", Log)}.");
        }
    }
}
