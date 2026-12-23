// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        if (k == 0)
        {
            Log("0");
        }
        else if (k == 1)
        {
            return;
        }
        else if (k == 2)
        {
            Log("2");
            while (true) { }
        #pragma warning disable CS0162
        }
        else
        {
            Log("e");
        }
        /*@a*/Log("s" + k);
    }
    static void Main()
    {
        for (int k = 0; k < 2; k++)
        {
            try { Run(k); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}

