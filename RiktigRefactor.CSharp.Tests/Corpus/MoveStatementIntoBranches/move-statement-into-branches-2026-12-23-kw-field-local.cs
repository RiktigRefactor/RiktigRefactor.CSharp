// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static int Prop { get => field; set {
        if (value % 2 == 0)
        {
            int @field = 5; Log(@field);
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/field += value;
    } }
    static void Run(int k)
    {
        Prop = k; Log(Prop);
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

