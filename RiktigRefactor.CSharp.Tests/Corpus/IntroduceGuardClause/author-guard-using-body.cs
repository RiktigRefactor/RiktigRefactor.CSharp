// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        /*@a*/if (a)
        {
            using var d = new D();
            L("work");
        }
        return G();
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    class D : IDisposable { public void Dispose() => L("disposed"); }
    static int G() { L("g"); return 1; }
}
