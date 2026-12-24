using System.Runtime.CompilerServices;
using System.Text;

[InterpolatedStringHandler]
ref struct Shouting
{
    readonly StringBuilder _text;

    public Shouting(int literalLength, int formattedCount) => _text = new StringBuilder();

    public void AppendLiteral(string text) => _text.Append(text);

    public void /*|*/AppendFormatted(int value) => _text.Append(value * 2);

    public void /*keep:|*/AppendDoubled(int value) => _text.Append(value * 2);

    public void AppendFormatted<T>(T value) => _text.Append(value);

    public override string ToString() => _text.ToString();
}

class Program
{
    static string Show(Shouting text) => text.ToString();

    static void Main()
    {
        var shown = Show($"{21}");
        if (shown != "42")
        {
            throw new System.Exception(shown);
        }
    }
}
