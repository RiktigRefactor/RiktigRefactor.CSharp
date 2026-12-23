// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int total = 7; static int Use(Func<int, int> f) => f(1);
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            int total = 50;
            Log(total);
        }
        else
        {
            return;
        }
        /*@a*/Log(Use(total => total + 1));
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

