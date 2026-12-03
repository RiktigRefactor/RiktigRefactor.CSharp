class Program
{
    static int /*|*/Twice(int x, int y)
    {
        return (x + y) * 2;
    }

    static void Main()
    {
        System.Func<int, int, int> twice = Twice;
        Check(twice(1, 2), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
