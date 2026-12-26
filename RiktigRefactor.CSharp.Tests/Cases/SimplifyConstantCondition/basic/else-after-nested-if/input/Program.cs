using System;

class Program
{
    static void Main()
    {
        var points = 0;
        bool a = true, b = false;
        if (a)
            /*|*/if (true)
            {
                if (b) points = 1;
            }
            else points = 3;
        else points = 2;

        Check(points, 0);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
