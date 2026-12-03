class Program
{
    static int Distance(int x, int y)
    {
        return x * x + y * y;
    }

    static void Main()
    {
        Check(/*|*/Distance(3, 4), 25);
        Check(Distance(0, 2), 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
