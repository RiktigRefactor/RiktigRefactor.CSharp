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
        int second = Trace("a");
        int first = Trace("bcd");
        var difference = first - second;
        if (difference != 2 || trace != "abcd")
        {
            throw new Exception($"Got {difference} {trace}");
        }
    }
}
