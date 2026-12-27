class Program
{
    static long Square(long side)
    {
        return /*[*/side * side/*]*/;
    }

    static void Main()
    {
        var side = 100_000;
        Check(Square(side), 10_000_000_000);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
