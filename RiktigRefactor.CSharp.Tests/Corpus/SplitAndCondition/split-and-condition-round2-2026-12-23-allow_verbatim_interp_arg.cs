// ATTACK a - --allow-caller-info-changes
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int t = 7;
    static int n;
    static object o = 5;
    static bool A() => true;
    static bool B() => true;
    static bool Next(out int x) { x = ++n; return true; }
    static List<Func<int>> fs = new();
    static T Run<T>(T v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); return v; }
    static void S(object? k = null) => Console.WriteLine("S" + k);
    static void Main()
    {
        /*@a*/if (A() && B())
        {
            Run($@"a
                {n:0
                0}" + @"
                c");
        }
        Console.WriteLine(P.t + " " + string.Join(",", fs.Select(f => f())));
    }
}
