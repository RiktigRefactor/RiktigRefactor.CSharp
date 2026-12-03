class Program
{
    static int /*|*/Sum(int x, int y = 5)
    {
        return x + y;
    }

    static void Main()
    {
        Check(Sum(1), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
