// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static void M(int x) => Log("int " + x); static void M(string x) => Log("str " + x);
    static void Run(int k)
    {
        dynamic d = k % 3 == 0 ? (object)"s" : k;
        if (k % 2 == 0)
        {
            Action<object> M = x => Log("local " + x);
            M(0);
        }
        else
        {
            Log("e");
        }
        /*@a*/M(d);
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

