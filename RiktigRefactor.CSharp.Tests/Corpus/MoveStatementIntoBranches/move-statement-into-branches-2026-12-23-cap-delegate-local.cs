// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static void Say(string s) => Console.WriteLine("member " + s);
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Action<string> Say = s => Console.WriteLine("local " + s);
            Say("x");
        }
        else
        {
            Log("e");
        }
        /*@a*/Say("hi");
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

