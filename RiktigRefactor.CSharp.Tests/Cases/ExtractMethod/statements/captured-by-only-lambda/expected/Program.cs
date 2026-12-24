using System;

class Program
{
    static void Main()
    {
        var limit = 3;
        Func<int, bool> above = Extracted(limit);
        if (!above(4) || above(limit))
        {
            throw new Exception("Expected the limit to be 3.");
        }
    }

    private static Func<int, bool> Extracted(int limit)
    {
        Func<int, bool> above = number => number > limit;
        return above;
    }
}
