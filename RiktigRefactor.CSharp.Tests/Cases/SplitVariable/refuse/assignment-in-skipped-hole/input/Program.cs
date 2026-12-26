using System;

class Program
{
    static void Log(bool isOn, [System.Runtime.CompilerServices.InterpolatedStringHandlerArgument(nameof(isOn))] Handler text)
    {
    }

    static void Main()
    {
        var number = 1;
        /*|*/number = 2;
        Log(false, $"{number = 5}");
        Check(number, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

[System.Runtime.CompilerServices.InterpolatedStringHandler]
struct Handler
{
    public Handler(int literalLength, int formattedCount, bool isOn, out bool isUsed) => isUsed = isOn;

    public void AppendFormatted(int value)
    {
    }
}
