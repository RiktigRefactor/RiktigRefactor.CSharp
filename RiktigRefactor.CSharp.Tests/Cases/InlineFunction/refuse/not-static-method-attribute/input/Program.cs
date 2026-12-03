class Program
{
    [System.Obsolete]
    static int Old(int value) => value + 1;

    static void Main()
    {
#pragma warning disable CS0612
        var result = /*|*/Old(1);
#pragma warning restore CS0612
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
