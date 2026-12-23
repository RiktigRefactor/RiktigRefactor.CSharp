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
            if (k > 1)
            {
                Log("t1");
            }
            else
            {
                return;
            }
        }
        else
        {
            if (k > 1) { Log("e1"); } else { Log("e0"); }
        }
        /*@a*/Log("s" + k);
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

