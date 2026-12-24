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
    static int Run(int points)
    {
        /*[*/foreach (var digit in points)
        {
        }/*]*/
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
