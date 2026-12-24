class Program
{
    static int Twice(Point point)
    {
        return (point.X + point.Y) * 2;
    }

    static void Main()
    {
        Check(Twice(new Point(1, 2)), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

public record Point(int X, int Y);
