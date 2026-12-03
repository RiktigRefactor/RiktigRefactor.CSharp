class Program
{
    static int /*|*/Twice(int x, int y)
    {
        return (x + y) * 2;
    }

    static void Main()
    {
        dynamic one = 1;
        Check(Twice(one, 2), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
