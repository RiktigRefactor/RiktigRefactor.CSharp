class Program
{
    static int Counter;

    static int Next()
    {
        Counter++;
        return Counter;
    }

    static int Twice(int value) => value * 2;

    static void Main()
    {
        var result = Next() + /*|*/Twice(Counter);
        Check(result, 3);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
