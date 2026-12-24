// ATTACK v0 -
// ATTACK v1 -
// ATTACK v2 -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static bool Chk(bool v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("chk:" + e.Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t")); return v; }
    static bool Chk2(object v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("chk:" + e.Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t")); return true; }
    static int t = 100;
    static int 中a = 1;

    static void Main()
    {

        {
            bool p = true, q = true; object o = 3;
            /*@v0*/if (p)
            {
                if (Chk2(() =>
                {
                    return 1;
                }))
                {
                    W("x");
                }
            }
        }

        {
            bool p = true, q = false; object o = 3;
            /*@v1*/if (p)
            {
                if (Chk2(() =>
                {
                    return 1;
                }))
                {
                    W("x");
                }
            }
        }

        {
            bool p = false, q = true; object o = 3;
            /*@v2*/if (p)
            {
                if (Chk2(() =>
                {
                    return 1;
                }))
                {
                    W("x");
                }
            }
        }

    }
}
