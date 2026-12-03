class Program
{
    static void /*|*/Bump(ref int x, int y)
    {
        x += y;
    }

    static void Main()
    {
        var a = 1;
        Bump(ref a, 2);
        Check(a, 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
