using System;
using System.Collections.Generic;

class Box
{
    public int Value;

    public Box() => Program.Log.Add("constructor");
}

class Program
{
    public static List<string> Log = new();

    static int Compute()
    {
        Log.Add("compute");
        return 1;
    }

    static void Main()
    {
        Box box;
        box = new Box { Value = /*[*/Compute()/*]*/ };
        if (string.Join(",", Log) != "constructor,compute")
        {
            throw new Exception($"Expected constructor,compute but got {string.Join(",", Log)}.");
        }
    }
}
