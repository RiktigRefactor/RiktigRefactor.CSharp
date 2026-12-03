class Point
{
    public int Marker = 7;
}

class Program
{
    static int /*|*/Twice(int x, int y)
    {
        return (x + y) * 2 + new Point().Marker;
    }

    static void Main()
    {
        Check(Twice(1, 2), 13);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
