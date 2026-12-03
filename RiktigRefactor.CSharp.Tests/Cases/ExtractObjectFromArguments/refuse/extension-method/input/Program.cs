static class Extensions
{
    public static int /*|*/Add(this int start, int x, int y)
    {
        return start + x + y;
    }
}

class Program
{
    static void Main()
    {
        Check(1.Add(2, 3), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
