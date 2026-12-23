// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static IEnumerable<string> Run(int k)
    {
        if (k % 2 == 0)
        {
            yield return "t";
        }
        else
        {
            yield return "e";
        }
        /*@a*/yield return "s" + k;
        yield return "after";
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { foreach (var s in Run(k)) Log(s); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}

