class Program
{
    static int /*|*/Describe(int x, int y)
    {
        var pair = (x, y);
        return pair.x * 10 + pair.y;
    }

    static void Main()
    {
        Check(Describe(1, 2), 12);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
