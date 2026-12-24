class Program
{
    static int Pick(bool flag)
    {
        var result = 0;
        if (flag)
        {
            return 1;
        }
        else
        {
            return 2;
        }
    }
    static void Main()
    {
        Check(Pick(true), 1);
        Check(Pick(false), 2);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
