class Program
{
    static int /*|*/Twice(int x, int y)
    {
        var point = 1;
        return (x + y) * 2 + point;
    }

    static void Main()
    {
        Check(Twice(1, 2), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
