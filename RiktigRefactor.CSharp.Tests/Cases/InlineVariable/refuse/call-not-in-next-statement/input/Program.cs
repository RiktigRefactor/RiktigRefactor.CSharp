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
        Mark("M");
        var doubled = n * 2;
        if (trace != "NM")
        {
            throw new Exception("trace " + trace);
        }
    }
}
