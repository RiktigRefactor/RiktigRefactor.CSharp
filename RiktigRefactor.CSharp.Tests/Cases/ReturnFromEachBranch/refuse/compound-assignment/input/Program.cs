class Program
{
    static int Pick(bool flag)
    {
        var result = 10;
        if (flag)
        {
            result = 1;
        }
        else
        {
            result += 5;
        }
        return /*|*/result;
    }
    static void Main()
    {
        Check(Pick(true), 1);
        Check(Pick(false), 15);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
