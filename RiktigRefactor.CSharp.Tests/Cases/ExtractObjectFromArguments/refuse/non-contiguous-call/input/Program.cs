using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Trace(string name, int value)
    {
        Log.Add(name);
        return value;
    }

    static int /*|*/Mix(int x, int y, int z)
    {
        return x * 100 + y * 10 + z;
    }

    static void Main()
    {
        var result = Mix(x: Trace("x", 1), z: Trace("z", 3), y: Trace("y", 2));
        if (result != 123 || string.Join(",", Log) != "x,z,y")
        {
            throw new System.Exception($"Got {result} and {string.Join(",", Log)}.");
        }
    }
}
