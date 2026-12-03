using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class Program
{
    static void Note(List<string> log, int value, [CallerArgumentExpression(nameof(value))] string expression = "")
    {
        log.Add(expression.Replace("\r\n", "\n"));
    }

    static void Run(List<string> log, int first, int second, bool go)
    {
        /*|*/if (go)
        {
            Note(log, first +
                second);
        }
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log, 1, 2, true);
        Check(string.Join(" ", log[0].Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries)), "first + second");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
