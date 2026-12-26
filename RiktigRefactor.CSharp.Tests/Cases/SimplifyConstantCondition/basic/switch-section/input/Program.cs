using System;

class Program
{
    static void Main()
    {
        var points = 1;
        switch (points)
        {
            case 1:
                /*|*/if (true)
                {
                    points = 2;
                    break;
                }
                else
                {
                    goto default;
                }
            default:
                points = 3;
                break;
        }

        Check(points, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
