// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int n = 100;
    static int F(string s, bool c)
    {
        /*@a*/if (c) return -1; else int.TryParse(s, out var n);
        return n;
    }
    static int G(string s, bool c)
    {
        /*@b*/if (c)
            int.TryParse(s, out var n);
        return n;
    }
    static int H(object o, bool c)
    {
        /*@c*/if (c)
            return -1;
        else
            L(o is int n ? n : -5);
        n++;
        return n;
    }
    static void Main() { L(F("5", true)); L(F("5", false)); L(G("7", true)); L(G("7", false)); L(H(3, true)); L(H(3, false)); L(n); }
}
