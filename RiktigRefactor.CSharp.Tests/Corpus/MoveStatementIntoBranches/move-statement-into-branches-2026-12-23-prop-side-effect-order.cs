// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int c; static int Counter { get { Log("get"); return c; } set { Log("set " + value); c = value; } } static int Next() { Log("next"); return 1; }
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Log(Counter);
        }
        else
        {
            Counter = 5;
        }
        /*@a*/Counter = Counter + Next();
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

