using System;

class Program
{
    static string trace = "";

    static int Next()
    {
        trace += "N";
        return 7;
    }

    static int Mark(string label)
    {
        trace += label;
        return 1;
    }

    static void Main()
    {
        var /*|*/n = Next();
        Func<int> read = () => n;
        var first = read();
        var second = read();
        if (first != 7 || second != 7 || trace != "N")
        {
            throw new Exception("trace " + trace);
        }
    }
}
