class Program
{
    static int /*|*/Twice(int x, int y)
    {
        Bump(ref x);
        return (x + y) * 2;
    }

    static void Bump(ref int value)
    {
        value++;
    }

    static void Main()
    {
        Check(Twice(1, 2), 8);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
