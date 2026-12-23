using System;
using System.Runtime.CompilerServices;

static class Extensions
{
    extension(ref int points)
    {
        public int Reset
        {
            get
            {
                points = 1;
                return 0;
            }
        }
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
            result += (points, result) switch
            {
                ({ Reset: 0 }, _) => "",
                _ => "C",
            };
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
