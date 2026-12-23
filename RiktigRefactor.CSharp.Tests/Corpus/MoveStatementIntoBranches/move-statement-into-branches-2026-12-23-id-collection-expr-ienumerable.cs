// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static HashSet<Delegate> set = new(); static HashSet<object> objs = new(ReferenceEqualityComparer.Instance);
    static void M() { }
    static IEnumerable<int> En(IEnumerable<int> e) => e;
    static void Run(int k)
    {
        for (int i = 0; i < 4; i++)
        {
            if ((i + k) % 2 == 0)
            {
                Log("t");
            }
            else
            {
                Log("e");
            }
            /*@a*/{ objs.Add(En([]).GetType()); objs.Add(En([1, 2]).GetType()); }
        }
        Log(set.Count + " " + objs.Count);
        set.Clear(); objs.Clear();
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

