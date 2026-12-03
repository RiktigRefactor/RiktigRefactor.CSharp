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
        var doubled = n * 2;
        if (doubled != 14 || trace != "N")
        {
            throw new Exception("doubled " + doubled + " trace " + trace);
        }
    }
}
