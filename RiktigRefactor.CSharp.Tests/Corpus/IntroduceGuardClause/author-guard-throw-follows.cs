// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        int n = 0;
        try
        {
            /*@a*/if (!a)
            {
                L("x");
            }
            throw new InvalidOperationException("m" + n);
        }
        catch (Exception e) { L(e.Message); return 3; }
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
