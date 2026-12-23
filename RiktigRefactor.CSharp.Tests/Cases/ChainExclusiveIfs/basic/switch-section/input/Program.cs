using System;

class Program
{
    static string Run(bool isShown, int points)
    {
        var result = "";
        switch (isShown)
        {
            case true:
                /*|*/if (points == 0)
                {
                    result += "A";
                }
                if (points == 1)
                {
                    result += "B";
                }

                break;
        }

        return result;
    }

    static void Main()
    {
        Check(Run(true, 0) + Run(true, 1) + Run(false, 1), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
