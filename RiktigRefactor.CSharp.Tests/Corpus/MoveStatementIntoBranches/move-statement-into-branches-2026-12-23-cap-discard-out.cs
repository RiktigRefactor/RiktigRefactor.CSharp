// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int cell; static void Get(out int v) { v = 42; }
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            ref int _ = ref cell;
            Log(_);
        }
        else
        {
            Log("e");
        }
        /*@a*/Get(out _);
        Log(cell);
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

