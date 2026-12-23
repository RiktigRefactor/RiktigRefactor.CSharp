// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static object gate = new();
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            lock (gate) { Log("t"); }
        }
        else
        {
            System.Threading.Monitor.Enter(gate);
            System.Threading.Monitor.Exit(gate);
        }
        /*@a*/lock (gate) { Log(System.Threading.Monitor.IsEntered(gate)); }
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

