using System;

class Point
{
    public Point(int x, int y) => Text = $"{x},{y}";

    public string Text { get; }
}

class Program
{
    static void Main()
    {
        var point = (Point)/*|*/new(1, 2);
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
