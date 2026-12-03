using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Pick(bool flag)
    {
        var result = "";
        Do(flag, ref result);
        return result;
    }

    static void Do(bool flag, ref string result)
    {
        /*|*/if (flag)
        {
            result = "yes";
        }
        else
        {
            result = "no";
        }
    }

    static void Main()
    {
        Check(Pick(true) + Pick(false), "yesno");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
