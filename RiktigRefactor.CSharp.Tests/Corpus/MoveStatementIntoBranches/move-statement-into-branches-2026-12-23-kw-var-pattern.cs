// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        object o = k;
        if (k % 2 == 0)
        {
            int var = 5;
            Log(var);
        }
        else
        {
            Log("e");
        }
        /*@a*/if (o is var (a, b)) { Log("tuple"); } else { Log(o is var z2 ? "var" : "no"); }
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
static class X { public static void Deconstruct(this object o, out int a, out int b) { a = 1; b = 2; } }
