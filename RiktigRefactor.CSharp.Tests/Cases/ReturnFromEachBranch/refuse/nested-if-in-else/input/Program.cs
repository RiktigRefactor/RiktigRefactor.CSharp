class Program
{
    static int Pick(bool first, bool second)
    {
        var result = 0;
        if (first)
        {
            result = 1;
        }
        else
        {
            if (second)
            {
                result = 2;
            }
            else
            {
                result = 3;
            }
        }
        return /*|*/result;
    }
    static void Main()
    {
        Check(Pick(true, false), 1);
        Check(Pick(false, true), 2);
        Check(Pick(false, false), 3);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
