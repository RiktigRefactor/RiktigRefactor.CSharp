class Program
{
    static void Bump(ref int number) => number++;

    static int Pick(bool flag)
    {
        var result = 0;
        Bump(ref result);
        if (flag)
        {
            result = result + 10;
        }
        else
        {
            result = result + 20;
        }
        return /*|*/result;
    }
    static void Main()
    {
        Check(Pick(true), 11);
        Check(Pick(false), 21);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
