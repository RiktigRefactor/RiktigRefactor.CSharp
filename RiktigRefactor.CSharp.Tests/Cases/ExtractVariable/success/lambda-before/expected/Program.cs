using System;

class Program
{
    static string trace = "";

    static int Trace(string text)
    {
        trace += text;
        return text.Length;
    }

    static int Call(Func<int> read, int value) => (read() * 10) + value;

    static void Main()
    {
        var count = 1;
        var value = count++;
        var result = Call(() => count, value);
        if (result != 21)
        {
            throw new Exception("Trace " + trace);
        }
    }
}
