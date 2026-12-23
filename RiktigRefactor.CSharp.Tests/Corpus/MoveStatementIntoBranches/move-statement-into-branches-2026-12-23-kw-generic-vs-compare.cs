// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;
    static int F<T, U>(int v) => v; static string G(int a) => "generic"; static string G(bool a, bool b) => "compare";
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            int F = 1, A = 2, B = 3;
            Log(F + A + B);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(G(F<A, B>(k)));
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
class A { } class B { }
