// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        int n = 0;
        Top:
        n++;
        if (n < 3)
        {
            Log("t" + n);
            goto Top;
        }
        else
        {
            Log("e");
        }
        /*@a*/Log("s" + n);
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

