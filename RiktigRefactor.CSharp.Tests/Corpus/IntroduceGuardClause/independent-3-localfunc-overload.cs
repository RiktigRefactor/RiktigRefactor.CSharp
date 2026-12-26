// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static string Helper(long v) => "long";
    static string F(bool c)
    {
        var r = Helper(1);
        /*@a*/if (c)
        {
            return r;
        }
        else
        {
            string Helper(int v) => "int";
            r += Helper(2);
        }
        return r;
    }
    static string G(bool c)
    {
        Func<string> f = () => Helper(1);
        /*@b*/if (!c)
        {
            string Helper(int v) => "int";
            L(Helper(2));
        }
        return f();
    }
    static void Main() { L(F(true)); L(F(false)); L(G(true)); L(G(false)); }
}
