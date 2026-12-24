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
        /*@a*/if (new W() && new W())
        {
            Run(1 +
                2);
        }
    }
    class W { public static bool operator true(W w) { Console.Write("T"); return true; } public static bool operator false(W w) { Console.Write("F"); return false; } public static W operator &(W a, W b) { Console.Write("&"); return a; } }
    static void Z()
    {
        Console.WriteLine(P.t + " " + string.Join(",", fs.Select(f => f())));
    }
}
