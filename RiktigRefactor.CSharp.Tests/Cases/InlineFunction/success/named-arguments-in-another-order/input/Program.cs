using System;

class Program
{
    static string trace = "";

    static int Trace(string text)
    {
        trace += text;
        return text.Length;
    }

    static int Subtract(int first, int second) => first - second;

    static void Main()
    {
        var difference = /*|*/Subtract(second: Trace("a"), first: Trace("bcd"));
        if (difference != 2 || trace != "abcd")
        {
            throw new Exception($"Got {difference} {trace}");
        }
    }
}
