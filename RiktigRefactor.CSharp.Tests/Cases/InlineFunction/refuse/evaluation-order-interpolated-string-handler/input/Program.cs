[System.Runtime.CompilerServices.InterpolatedStringHandler]
public ref struct SkippedText
{
    public SkippedText(int literalLength, int formattedCount, out bool isEnabled) => isEnabled = false;

    public void AppendLiteral(string text)
    {
    }

    public void AppendFormatted<T>(T value)
    {
    }
}

static class Log
{
    public static void Write(SkippedText text)
    {
    }
}

class Program
{
    static int calls;

    static int Next() => ++calls;

    static int Twice(int value) => value + value;

    static void Main()
    {
        Log.Write($"{/*|*/Twice(Next())}");
        if (calls != 0)
        {
            throw new System.Exception("The handler left the call out.");
        }
    }
}
