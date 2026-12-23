// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static HashSet<object> objs = new(ReferenceEqualityComparer.Instance); static U Id<U>(U u) => u;
    static void Run<T>(T k)
    {
        if (k is int)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/objs.Add((Func<T, T>)Id);
        Log("after");
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Run(k); Run("s"); Log(objs.Count); objs.Clear(); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}

