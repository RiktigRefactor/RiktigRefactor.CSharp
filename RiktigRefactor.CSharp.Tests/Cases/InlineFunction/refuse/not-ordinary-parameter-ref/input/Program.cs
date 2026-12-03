class Program
{
    static int Bump(ref int value)
    {
        return value + 1;
    }

    static void Main()
    {
        var number = 1;
        var result = /*|*/Bump(ref number);
        Check(result, 2);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
