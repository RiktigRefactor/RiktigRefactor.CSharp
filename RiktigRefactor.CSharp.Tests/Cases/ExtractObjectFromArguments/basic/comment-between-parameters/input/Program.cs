class Program
{
    static int /*|*/Twice(int x, /* the second */ int y)
    {
        return (x + y) * 2;
    }

    static void Main()
    {
        Check(Twice(1, 2), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
