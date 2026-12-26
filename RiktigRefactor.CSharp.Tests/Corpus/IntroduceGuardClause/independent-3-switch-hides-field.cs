// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int total = 100;
    static int F(int k, bool c)
    {
        switch (k)
        {
            case 1:
                /*@a*/if (c)
                {
                    int total = 1;
                    L(total);
                }
                break;
            case 2:
                total = 5;
                break;
        }
        return total;
    }
    static int G(int k, bool c)
    {
        switch (k)
        {
            case 2:
                total += 7;
                break;
            case 1:
                /*@b*/if (c)
                {
                    break;
                }
                else
                {
                    int total = 1;
                    L(total);
                }
                break;
        }
        return 0;
    }
    static void Main() { L(F(1, true)); L(F(2, true)); L(F(1, false)); L(G(1, false)); L(G(2, false)); L(total); }
}
