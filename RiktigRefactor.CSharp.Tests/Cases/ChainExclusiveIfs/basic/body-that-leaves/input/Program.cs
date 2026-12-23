using System;

class Program
{
    static string Run(int[] values)
    {
        var result = "";
        foreach (var value in values)
        {
            var points = value;
            /*|*/if (points == 0)
            {
                continue;
            }
            else if (points == 1)
            {
                return result + "return";
            }
            if (points == 2)
            {
                result += "two";
            }

            result += "end";
        }

        return result;
    }

    static void Main()
    {
        Check(Run([0, 2, 3, 1, 2]), "twoendendreturn");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
