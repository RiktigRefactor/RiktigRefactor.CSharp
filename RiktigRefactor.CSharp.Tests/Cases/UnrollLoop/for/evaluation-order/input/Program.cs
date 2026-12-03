using System;
using System.Collections.Generic;

class Program
{
    static string Trace = "";

    static void Record(string step) => Trace += step + ",";

    static void Main()
    {
        Trace = "";
        /*|*/for (int i = 0; i < 3; i++)
        {
            Record("body" + i);
        }

        Record("after");
        if (Trace != "body0,body1,body2,after,")
        {
            throw new Exception($"Expected \"body0,body1,body2,after,\".");
        }
    }
}
