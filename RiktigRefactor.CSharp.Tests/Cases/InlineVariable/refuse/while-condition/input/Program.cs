using System;

class Program
{
    static string trace = "";

    static int Next()
    {
        trace += "N";
        return 7;
    }

    static void Main()
    {
        var count = 0;
        var /*|*/n = Next();
        while (count < n)
        {
            count++;
        }
        if (count != 7 || trace != "N")
        {
            throw new Exception("trace " + trace);
        }
    }
}
