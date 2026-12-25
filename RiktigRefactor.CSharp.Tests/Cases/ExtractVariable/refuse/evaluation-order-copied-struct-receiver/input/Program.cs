using System;

struct Range
{
    public int Start;

    public int Offset(int by) => Start + by;
}

struct Window
{
    public readonly Range Range;

    public Window(int start)
    {
        Range = new Range { Start = start };
    }
}

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static void Main()
    {
        var window = new Window(10);
        int Advance()
        {
            window = new Window(100);
            return 1;
        }

        Expect("11", (window.Range.Offset(/*[*/Advance()/*]*/)).ToString());
    }
}
