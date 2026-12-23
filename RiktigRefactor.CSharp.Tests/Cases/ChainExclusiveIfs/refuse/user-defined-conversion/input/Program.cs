using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    struct Points(int value)
    {
        public static implicit operator int(Points points) => points.Read();
        int Read()
        {
            Log.Add("read");
            return value;
        }
    }

    static string Run(Points points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(new Points(0)) + string.Join(",", Log), "Aread,read");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
