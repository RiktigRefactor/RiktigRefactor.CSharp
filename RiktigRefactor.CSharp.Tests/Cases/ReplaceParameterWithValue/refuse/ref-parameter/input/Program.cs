class Program
{
    static void Bump(ref int /*|*/amount, int by)
    {
        amount += by;
    }

    static void Main()
    {
        var total = 1;
        Bump(ref total, 2);
        Check(total, 3);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
