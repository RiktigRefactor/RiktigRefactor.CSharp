using System;

class Program
{
    static string Run(object source)
    {
        var result = "";
        if (source is Source(var points, _))
        {
            if (points == 1)
            {
                result += "A";
            }
            else if (points == 2)
            {
                result += "B";
            }
        }

        return result;
    }

    static void Main() => Check(Run(new Source(1, 0)) + Run(new Source(2, 0)), "AB");

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

record Source(int Number, int Other);
