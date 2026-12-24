using System;

class Box<T>
{
    public Box(string name, T value) => Text = $"{value} {name}";

    public string Text { get; }
}

class Program
{
    static void Main()
    {
        Check(new Box<int>("a", 1).Text, "1 a");
        Box<string> box = new("c", "b");
        Check(box.Text, "b c");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
