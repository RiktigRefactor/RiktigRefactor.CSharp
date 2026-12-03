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
        var picked = enabled ? n : 0;
        if (picked != 0 || trace != "N")
        {
            throw new Exception("trace " + trace);
        }
    }
}
