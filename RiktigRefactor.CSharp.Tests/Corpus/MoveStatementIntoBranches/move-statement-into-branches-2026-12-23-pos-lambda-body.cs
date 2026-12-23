// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        Action<int> a = v =>
        {
            if (v % 2 == 0)
            {
                Log("t");
            }
            else
            {
                Log("e");
            }
            /*@a*/Log("s" + v);
        };
        a(k);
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

