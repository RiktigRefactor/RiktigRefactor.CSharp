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
        var enabled = false;
        var /*|*/n = Next();
        var ok = enabled && n > 0;
        if (ok || trace != "N")
        {
            throw new Exception("trace " + trace);
        }
    }
}
