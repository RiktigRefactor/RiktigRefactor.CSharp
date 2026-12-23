using System;
using System.Runtime.CompilerServices;

class Score
{
    public void operator +=(in int points) => Unsafe.AsRef(in points) = 1;
}

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
            var score = new Score();
            score += points;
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
