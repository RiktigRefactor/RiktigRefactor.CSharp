// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        int n = 0;
        foreach (var i in new[] { 1, 2, 3, 4 })
        {
            /*@a*/if (i % 2 == 0 && a)
            {
                n += i;
            }
            continue;
        }
        for (int i = 0; i < 5; i++)
        {
            /*@b*/if (i < 3)
            {
                n += i;
            }
            else
            {
                break;
            }
            n *= 2;
        }
        do
        {
            /*@c*/if (b)
            {
                n++;
                continue;
            }
            else
            {
                n += 7;
            }
            n++;
        } while (n < 90);
        while (true)
        {
            /*@d*/if (n < 100)
            {
                n += 9;
            }
            break;
        }
        return n;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
