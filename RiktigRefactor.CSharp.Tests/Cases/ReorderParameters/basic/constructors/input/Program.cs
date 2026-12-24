using System;

class Point
{
    public /*|*/Point(int x, int y)
    {
        Text = $"{x},{y}";
    }

    public Point(int x)
        : this(x, 0)
    {
    }

    public string Text { get; }

    public string Name { get; init; } = "";
}

class Corner : Point
{
    public Corner(int size)
        : base(size, -size)
    {
    }
}

class Edge(int size) : Point(size, 1);

class Program
{
    static void Main()
    {
        Check(new Point(1, 2).Text, "1,2");
        Point target = new(3, 4) { Name = "t" };
        Check(target.Text, "3,4");
        Check(new Point(5).Text, "5,0");
        Check(new Corner(6).Text, "6,-6");
        Check(new Edge(7).Text, "7,1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
