// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    const bool Yes = true;
    static void Run(int k)
    {
        if (!Yes)
        {
            Log("dead");
        }
        else
        {
            if (k > 1) return;
            Log("e");
        }
        /*@a*/Log("s" + k);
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

