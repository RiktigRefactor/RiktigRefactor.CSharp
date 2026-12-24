using System;

class Box<T>
{
    public /*|*/Box(T value, string name) => Text = $"{value} {name}";

    public string Text { get; }
}

class Program
{
    static void Main()
    {
        Check(new Box<int>(1, "a").Text, "1 a");
        Box<string> box = new("b", "c");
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
