using System;
using System.Runtime.CompilerServices;

[InterpolatedStringHandler]
struct Handler
{
    public string Text;

    public /*|*/Handler(int length, int count) => Text = $"{length} {count}";

    public void AppendLiteral(string text)
    {
    }

    public void AppendFormatted(int value)
    {
    }
}

class Program
{
    static string Show(Handler handler) => handler.Text;

    static void Main()
    {
        Check(Show($"abc{1}de{2}"), "5 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
