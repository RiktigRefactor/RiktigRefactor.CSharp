using System;

class Program
{
    static void Main()
    {
        var limit = 3;
        Func<int, bool> isSmall = n => n < limit;
        var doubled = Extracted(limit);
        if (doubled != 6 || !isSmall(2) || isSmall(4))
        {
            throw new Exception($"Twice the limit should be 6, but is {doubled}, and the lambda should still compare with 3.");
        }
    }

    private static int Extracted(int limit) => limit * 2;
}
