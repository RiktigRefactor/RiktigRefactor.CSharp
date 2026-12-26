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
            T(n +
                1);
        }
        return n;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    static void T(int v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string s = "") => L(s.Replace("\n", "|") + v);
}
