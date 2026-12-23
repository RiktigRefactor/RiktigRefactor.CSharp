// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int state; static bool Filter(Exception e) { Log("filter " + state + " " + e.Message); return true; }
    static void Run(int k)
    {
        try
        {
        if (k % 2 == 0)
        {
            state = 1;
        }
        else
        {
            state = 2;
        }
        /*@a*/throw new InvalidOperationException("s" + state);
        }
        catch (Exception ex) when (Filter(ex)) { Log("caught " + state); }
        finally { state = 0; }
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

