using System;
using System.Runtime.CompilerServices;

struct Score
{
    public static implicit operator Score(in int points)
    {
        Unsafe.AsRef(in points) = 1;
        return default;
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
            Score score = points;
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
