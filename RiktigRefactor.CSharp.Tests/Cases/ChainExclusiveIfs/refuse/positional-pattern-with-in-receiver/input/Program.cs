using System;
using System.Runtime.CompilerServices;

static class Extensions
{
    public static void Deconstruct(this in int points, out int tens, out int ones)
    {
        (tens, ones) = (points / 10, points % 10);
        Unsafe.AsRef(in points) = 1;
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
            _ = points is (0, 0);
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
