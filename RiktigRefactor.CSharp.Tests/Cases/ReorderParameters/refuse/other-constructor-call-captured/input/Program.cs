using System;

class Label
{
    public /*|*/Label(string text, int count) => Text = $"first {text} {count}";

    public Label(object count, object text) => Text = $"second {text} {count}";

    public string Text { get; }
}

class Program
{
    static void Main()
    {
        Check(new Label("a", 1).Text, "first a 1");
        Check(new Label(1, "a").Text, "second a 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
