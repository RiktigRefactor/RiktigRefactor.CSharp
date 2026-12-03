class Program
{
    static int /*|*/Mix(int x, int middle, int y)
    {
        return x * 100 + middle * 10 + y;
    }

    static void Main()
    {
        Check(Mix(1, 2, 3), 123);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
