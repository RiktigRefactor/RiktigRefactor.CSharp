interface IMath
{
    static int /*|*/Twice(int x, int y)
    {
        return (x + y) * 2;
    }
}

class Program
{
    static void Main()
    {
        Check(IMath.Twice(1, 2), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
