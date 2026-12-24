using System;

class Program
{
    static void Main()
    {
        var limit = 3;
        Func<int, bool> above = ((Func<int, Func<int, bool>>)(static (limit) =>
        {
            Func<int, bool> above = number => number > limit;
            return above;
        }))(limit);
        if (!above(4) || above(limit))
        {
            throw new Exception("Expected the limit to be 3.");
        }
    }
}
