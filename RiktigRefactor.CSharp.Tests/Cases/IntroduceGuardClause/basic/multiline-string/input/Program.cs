using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Result = "";

    static void Run(bool go)
    {
        /*|*/if (go)
        {
            Result = @"line one
    indented line";
            /* a comment
                spanning lines */
            Result += """
                raw
                  text
                """;
        }
    }

    static void Main()
    {
        Run(true);
        Check(Result, "line one\n    indented lineraw\n  text");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
