class Program
{
    static int Twice(int x, int y)
    {
        var /*|*/total = x + y;
        return total * 2;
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
