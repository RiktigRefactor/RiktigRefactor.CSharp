using System;

class Program
{
    static string trace = "";

    static int Trace(string text)
    {
        trace += text;
        return text.Length;
    }

    static int[] Sizes(int first)
    {
        return new[] { first, /*[*/Trace("abc")/*]*/, Trace("d") };
    }

    static void Main()
    {
        var sizes = Sizes(5);
        if (string.Join(",", sizes) != "5,3,1" || trace != "abcd")
        {
            throw new Exception("Trace " + trace);
        }
    }
}
