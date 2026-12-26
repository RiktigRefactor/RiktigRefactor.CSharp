// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        int n = int.MaxValue;
        unchecked
        {
            checked
            {
                /*@a*/if (a)
                {
                    n = 1;
                }
                return n - 1 + 1;
            }
        }
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
