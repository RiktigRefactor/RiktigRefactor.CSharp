// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        int n = 4;
        /*@a*/if (a)
        {
            n++;
        }
        return T(n +
            1);
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    static int T(int v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string s = "") { L(s.Replace("\n", "|") + v); return v; }
}
