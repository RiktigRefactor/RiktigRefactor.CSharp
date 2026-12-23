using System;
using System.Linq;

class Program
{
    static string Run(int points)
    {
        var result = "";
        var sums = from number in new[] { 1 } where number > points select number + points;
        if (points == 0)
        {
            result += "A";
            result += sums.Count();
        }
        else if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        if (Run(0) != "A1")
        {
            throw new Exception(Run(0));
        }
    }
}
