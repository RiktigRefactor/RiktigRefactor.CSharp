// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static string E(object? v, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(v))] string? e = null) => "[" + e + "]";
    static string E2(object? v, object? w, [System.Runtime.CompilerServices.CallerArgumentExpression("w")] string? e = null) => "[" + e + "]";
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
        /*@a*/Log((k > 1 ? "ab" +
            "c" : null)?.Ex());
        Log("after");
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
static class X { public static string? Ex(this string v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) => e; }
