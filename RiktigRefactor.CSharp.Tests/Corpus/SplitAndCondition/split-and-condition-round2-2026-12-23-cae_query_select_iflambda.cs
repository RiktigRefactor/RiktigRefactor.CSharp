// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class S { public int Select(Func<int, int> f, [CallerArgumentExpression("f")] string e = "") { Console.WriteLine("[" + e + "]"); return f(1); } }
static class L { public static int F(Action a) { a(); return 1; } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        var r = from x in new S() select L.F(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); });
    }
}
