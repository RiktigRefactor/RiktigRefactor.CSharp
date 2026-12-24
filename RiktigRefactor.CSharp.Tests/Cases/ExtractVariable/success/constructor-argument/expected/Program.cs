using System;

class Program
{
    static string trace = "";

    static int Trace(string text)
    {
        trace += text;
        return text.Length;
    }

    static void Main()
    {
        var value = Trace("abc");
        var text = new string('x', value);
        if (text != "xxx" || trace != "abc")
        {
            throw new Exception("Trace " + trace);
        }
    }
}
