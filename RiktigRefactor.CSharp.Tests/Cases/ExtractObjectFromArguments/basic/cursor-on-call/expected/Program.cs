class Program
{
    static int Distance(Point point)
    {
        return point.X * point.X + point.Y * point.Y;
    }

    static void Main()
    {
        Check(Distance(new Point(3, 4)), 25);
        Check(Distance(new Point(0, 2)), 4);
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
