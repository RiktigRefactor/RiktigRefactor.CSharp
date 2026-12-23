// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int _p;
    static int Prop { set {
            if (value % 2 == 0)
            {
                _p = 1;
            }
            else
            {
                _p = 2;
            }
            /*@a*/_p += value;
        } }
    static void Run(int k)
    {
        Prop = k; Log(_p);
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

