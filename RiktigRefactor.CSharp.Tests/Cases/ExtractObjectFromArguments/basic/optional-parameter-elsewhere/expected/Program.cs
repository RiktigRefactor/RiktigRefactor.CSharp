class Program
{
    static int Offset(Point point, int bonus = 10)
    {
        return point.X + point.Y + bonus;
    }

    static void Main()
    {
        Check(Offset(new Point(1, 2)), 13);
        Check(Offset(new Point(1, 2), 0), 3);
        Check(Offset(new Point(1, 2), bonus: 5), 8);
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
