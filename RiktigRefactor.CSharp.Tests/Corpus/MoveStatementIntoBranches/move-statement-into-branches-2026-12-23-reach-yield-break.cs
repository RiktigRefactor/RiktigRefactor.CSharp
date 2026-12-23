// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static IEnumerable<string> It(int k)
    {
        if (k % 2 == 0)
        {
            yield return "t";
            if (k > 1) yield break;
        }
        else if (k == 1)
        {
            yield break;
        }
        else
        {
            yield return "e";
        }
        /*@a*/yield return "s" + k;
        yield return "after";
    }
    static void Run(int k)
    {
        foreach (var s in It(k)) Log(s);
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

