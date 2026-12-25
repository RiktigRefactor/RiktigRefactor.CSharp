using System;

struct Point
{
    public int X;

    public bool IsStill(Func<object> previous)
    {
        return base.Equals(/*[*/previous()/*]*/);
    }
}

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static Point _position = new Point { X = 1 };

    static void Main()
    {
        Expect("True", (_position.IsStill(() =>
        {
            object before = _position;
            _position = new Point { X = 2 };
            return before;
        })).ToString());
    }
}
