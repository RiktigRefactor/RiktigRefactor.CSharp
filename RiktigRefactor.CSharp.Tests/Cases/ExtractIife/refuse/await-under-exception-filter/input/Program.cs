using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static string log = "";

    static bool Filter()
    {
        log += "filter ";
        return true;
    }

    static async Task<string> Work()
    {
        try
        {
            /*[*/await Task.Yield();
            try
            {
                throw new InvalidOperationException();
            }
            finally
            {
                log += "finally ";
            }/*]*/
        }
        catch (InvalidOperationException) when (Filter())
        {
            log += "catch";
        }

        return log;
    }

    static void Main()
    {
        Check(Work().GetAwaiter().GetResult(), "filter finally catch");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
