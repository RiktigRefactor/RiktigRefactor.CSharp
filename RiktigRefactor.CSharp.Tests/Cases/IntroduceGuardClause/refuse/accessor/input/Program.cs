using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Stored = "";

    static bool Flag
    {
        set
        {
            /*|*/if (value)
            {
                Stored += "set;";
            }
        }
    }

    static void Main()
    {
        Flag = true;
        Flag = false;
        Check(Stored, "set;");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
