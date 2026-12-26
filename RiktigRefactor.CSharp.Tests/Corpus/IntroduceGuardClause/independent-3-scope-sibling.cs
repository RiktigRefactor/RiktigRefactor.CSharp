// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int F(bool c)
    {
        /*@a*/if (c)
        {
            int x = 1;
            return x;
        }
        else
        {
            int x = 2;
            L(x);
        }
        return 0;
    }
    static void Main() { L(F(true)); L(F(false)); }
}
