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
        if (k % 2 == 0)
        {
            int T = 100;
            Log(T);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log((T)(k));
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
struct T { int v; public static explicit operator T(int i) => new T { v = i }; public static T operator -(T a) => a; public override string ToString() => "T" + v; }
