using System;

class Program
{
    static void Main()
    {
        var points = 0;
        /*|*/if ((object)"a" == (object)"a")
        {
            points = 1;
        }
        else
        {
            points = 2;
        }

        Check(points, 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
