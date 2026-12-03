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
        var /*|*/unused = Next();
        if (trace != "N")
        {
            throw new Exception("trace " + trace);
        }
    }
}
