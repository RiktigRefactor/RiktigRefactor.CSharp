// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        var m = new M();
        /*@a*/if (m)
        {
            L("t");
        }
        return 1;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    class M { public static bool operator true(M m) => true; public static bool operator false(M m) => true; public static bool operator !(M m) => true; }
}
