using System;

class Point
{
    public Point(int y, int x) => Text = $"{x},{y}";

    public string Text { get; }
}

class Corner() : Point(2, 1)
{
    public Corner(int size)
        : this() => _ = size;
}

class Side : Point
{
    public Side()
        : base(4, 3)
    {
    }
}

class Program
{
    static void Main()
    {
        Check(new Corner().Text, "1,2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
