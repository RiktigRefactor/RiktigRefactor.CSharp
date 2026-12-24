using System;

class Program
{
    static string trace = "";

    static int Trace(string text)
    {
        trace += text;
        return text.Length;
    }

    static int Add(int first, int second) => first + second;

    static void Main()
    {
        var count = 4;
        var value = count * 2;
        var sum = Add(Trace("abc"), value);
        if (sum != 11)
        {
            throw new Exception("Trace " + trace);
        }
    }
}
