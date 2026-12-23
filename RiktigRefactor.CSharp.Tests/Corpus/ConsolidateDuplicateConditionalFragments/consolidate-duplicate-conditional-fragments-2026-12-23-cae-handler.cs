// ATTACK a -
// ATTACK b -
// ATTACK d -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Log(H h) => T(h.S);
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int a = 1, b = 2;
        /*@a*/if (c)
        {
            T("t");
            Log($"x{a +
                b}y");
        }
        else
        {
            T("f");
            Log($"x{a +
                b}y");
        }
        /*@b*/if (c)
        {
            T("t");
            Log($"""
                x{a +
                b}y
                """);
        }
        else
        {
            T("f");
            Log($"""
                x{a +
                b}y
                """);
        }
        /*@d*/if (c)
        {
            T("t");
            Log($"x{a + b}y");
        }
        else
        {
            T("f");
            Log($"x{a + b}y");
        }
    }
}

[System.Runtime.CompilerServices.InterpolatedStringHandler]
struct H {
    public string S;
    public H(int l, int f) { S = ""; }
    public void AppendLiteral(string s) { S += s; }
    public void AppendFormatted<T>(T v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) { S += v + "<" + e + ">"; }
}