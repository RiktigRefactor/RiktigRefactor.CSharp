// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Log(Lazy2.V);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(Lazy1.V);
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
static class Lazy1 { public static int V = Init(); static int Init() { Console.WriteLine("init Lazy1"); return 3; } }
static class Lazy2 { public static int V = Init(); static int Init() { Console.WriteLine("init Lazy2"); return 4; } }
