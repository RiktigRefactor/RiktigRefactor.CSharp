using System;
using System.Runtime.CompilerServices;

[InterpolatedStringHandler]
struct Handler(int length, int count, bool enabled)
{
    public string Text = $"{length + count} {enabled}";

    public void AppendLiteral(string text)
    {
    }
}

class Program
{
    static string /*|*/Show(bool enabled, [InterpolatedStringHandlerArgument("enabled")] Handler text) => $"{enabled} {text.Text}";

    static void Main()
    {
        Check(Show(true, $"abc"), "True 3 True");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
