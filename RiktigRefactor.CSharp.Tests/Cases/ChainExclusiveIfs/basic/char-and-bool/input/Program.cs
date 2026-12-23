using System;

class Program
{
    static string Run(char letter)
    {
        var result = "";
        /*|*/if (letter == 'A')
        {
            result += "A";
        }
        if (letter == 66)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run('A') + Run('B') + Run('C'), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
