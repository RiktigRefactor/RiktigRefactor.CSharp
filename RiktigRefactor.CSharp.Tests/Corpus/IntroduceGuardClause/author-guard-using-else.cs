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
            return 1;
        }
        else
        {
            using var d = new D();
            L("work");
        }
        L("after");
        return 2;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    class D : IDisposable { public void Dispose() => L("disposed"); }
}
