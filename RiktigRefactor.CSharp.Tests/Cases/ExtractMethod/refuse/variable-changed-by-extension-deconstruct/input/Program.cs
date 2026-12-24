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
    static int Run(int points)
    {
        /*[*/_ = points is (0, 0);/*]*/
        return points;
    }

    static void Main()
    {
        if (Run(0) != 1)
        {
            throw new Exception("points " + Run(0));
        }
    }
}
