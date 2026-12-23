using System;
using System.Runtime.CompilerServices;

struct Score
{
    public static Score operator +(in int points, Score score)
    {
        Unsafe.AsRef(in points) = 1;
        return score;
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
            _ = points + default(Score);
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
