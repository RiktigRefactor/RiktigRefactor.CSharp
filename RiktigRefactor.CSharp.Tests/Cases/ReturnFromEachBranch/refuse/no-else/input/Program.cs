class Program
{
    static int Pick(bool flag)
    {
        var result = 5;
        if (flag)
        {
            result = 1;
        }
        return /*|*/result;
    }
    static void Main()
    {
        Check(Pick(true), 1);
        Check(Pick(false), 5);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
