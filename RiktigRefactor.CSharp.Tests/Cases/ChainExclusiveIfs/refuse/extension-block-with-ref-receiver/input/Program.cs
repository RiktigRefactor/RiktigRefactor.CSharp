using System;

static class Extensions
{
    extension(ref int value)
    {
        public void Set() => value = 1;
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
            points.Set();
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
