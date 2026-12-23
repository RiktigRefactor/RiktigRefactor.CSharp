// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static string Over(int i) => "int"; static string Over(string s) => "str";
    static void Run(int k)
    {
        dynamic d = k % 3 == 0 ? "s" : (object)k;
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(Over(d));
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

