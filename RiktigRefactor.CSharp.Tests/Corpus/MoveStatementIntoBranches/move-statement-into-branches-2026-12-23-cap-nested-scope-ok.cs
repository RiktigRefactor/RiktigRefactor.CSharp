// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int total;
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            { int total = 5; Log(total); }
            foreach (var total in new[] { 1 }) Log(total);
        }
        else
        {
            for (int total = 0; total < 1; total++) Log(total);
        }
        /*@a*/total = k + 10;
        Log(P.total);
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

