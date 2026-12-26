// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        using var e = new D("e");
        while (true)
        {
            using var g = new D("g");
            /*@a*/if (a)
            {
                return 1;
            }
            else
            {
                using var d = new D("d");
                L("work");
                a = true;
            }
        }
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    class D(string n) : IDisposable { public void Dispose() => L("disposed" + n); }
}
