using System;

class Point
{
    public /*|*/Point(int x = 0, int y = 0) => Text = $"{x},{y}";

    public string Text { get; }
}

class Side : Point
{
    public Side()
#if NEVER
        : base(1, 2)
#endif
    {
    }
}

class Program
{
    static void Main()
    {
        Check(new Side().Text, "0,0");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
