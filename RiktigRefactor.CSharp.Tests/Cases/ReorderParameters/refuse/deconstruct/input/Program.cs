using System;

class Point
{
    public void /*|*/Deconstruct(out int x, out int y) => (x, y) = (1, 2);
}

class Program
{
    static void Main()
    {
        var (x, y) = new Point();
        Check(x + " " + y, "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
