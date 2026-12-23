using System;
using System.Runtime.CompilerServices;

static class Extensions
{
    public static CharEnumerator GetEnumerator(this in int points)
    {
        Unsafe.AsRef(in points) = 1;
        return "".GetEnumerator();
    }
}

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
            foreach (var digit in points)
            {
            }
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        if (Run(0) != "AB")
        {
            throw new Exception(Run(0));
        }
    }
}
