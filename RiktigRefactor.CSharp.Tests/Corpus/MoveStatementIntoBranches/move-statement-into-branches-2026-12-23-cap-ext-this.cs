// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int s = 4;
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            string s = "local";
            Log(s);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(s.Twice());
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
static class X { public static string Twice(this int i) => "int" + i * 2; public static string Twice(this string s) => s + s; }
