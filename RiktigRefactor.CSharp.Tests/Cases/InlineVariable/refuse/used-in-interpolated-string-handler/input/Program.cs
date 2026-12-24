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

    static void Main()
    {
        var /*|*/next = Next();
        Log.Write($"{next}");
        if (calls != 1)
        {
            throw new System.Exception("Next is called once.");
        }
    }
}
