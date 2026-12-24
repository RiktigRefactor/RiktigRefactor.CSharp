using System;

class Program
{
    static string trace = "";

    static int Trace(string text)
    {
        trace += text;
        return text.Length;
    }

    static (int, int) Pair() => (Trace("called"), 1);

    static void Main()
    {
        var values = new int[1];
        var index = 5;
        var other = 0;
        try
        {
            (values[index], other) = /*[*/Pair()/*]*/;
        }
        catch (IndexOutOfRangeException)
        {
            trace += other;
        }

        if (trace != "0")
        {
            throw new Exception("Trace " + trace);
        }
    }
}
