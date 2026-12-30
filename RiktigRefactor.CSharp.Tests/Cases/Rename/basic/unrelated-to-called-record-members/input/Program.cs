using System;

record Point(int X, int Y);

class Program
{
    static int /*|*/Count() => 1;

    static void Main()
    {
        var point = new Point(1, 2);
        var same = new Point(1, 2);
        point.Deconstruct(out var x, out var y);

        Check(Count() == 1);
        Check(point.ToString() == "Point { X = 1, Y = 2 }");
        Check(point.Equals(same));
        Check(point.Equals(other: same));
        Check(point.Equals((object)same));
        Check(point.GetHashCode() == same.GetHashCode());
        Check((x, y) == (1, 2));
    }

    static void Check(bool holds)
    {
        if (!holds)
            throw new Exception("The members that the compiler gives the record must do the same.");
    }
}
