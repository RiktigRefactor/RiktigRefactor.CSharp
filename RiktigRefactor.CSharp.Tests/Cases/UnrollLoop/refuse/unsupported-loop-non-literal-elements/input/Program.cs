using System;
using System.Collections.Generic;

class Program
{
    static string Trace = "";
    static int counter;

    static int Next()
    {
        counter++;
        Trace += "next" + counter + ",";
        return counter;
    }

    static void Main()
    {
        Trace = "";
        /*|*/foreach (var number in new[] { Next(), Next() })
        {
            Trace += "body" + number + ",";
        }

        if (Trace != "next1,next2,body1,body2,")
        {
            throw new Exception($"Expected \"next1,next2,body1,body2,\".");
        }
    }
}
