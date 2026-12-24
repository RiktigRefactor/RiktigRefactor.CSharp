using System;

class Point
{
    public Point(int y, int x) => Text = $"{x},{y}";

    public string Text { get; }
}

class Program
{
    static void Main()
    {
        var point = (Point)new(2, 1);
        Check(point.Text, "1,2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
