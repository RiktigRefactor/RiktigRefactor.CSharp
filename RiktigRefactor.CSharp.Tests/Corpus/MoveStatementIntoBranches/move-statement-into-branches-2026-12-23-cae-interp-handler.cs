// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;
    static void Show(H h) => Log(h.S);
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/Show($"x{k
            + 1}y");
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Run(k); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}
[InterpolatedStringHandler]
struct H
{
    public string S;
    public H(int a, int b) { S = ""; }
    public void AppendLiteral(string s) { S += s; }
    public void AppendFormatted<T>(T v, [CallerArgumentExpression("v")] string? e = null) { S += "[" + e + "]"; }
}
