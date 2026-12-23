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
        if (letter == 65)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run('A'), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
