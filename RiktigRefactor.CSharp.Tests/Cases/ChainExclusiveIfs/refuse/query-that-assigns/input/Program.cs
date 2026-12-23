using System;
using System.Linq;

class Program
{
    static string Run(int points)
    {
        var result = "";
        var assignments = from number in new[] { 1 } select points = number;
        /*|*/if (points == 0)
        {
            result += "A";
            _ = assignments.Last();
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
