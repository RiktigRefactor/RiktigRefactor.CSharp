// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;


partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static int t = 100, cnt = 0, n = 0; static bool x = true; static List<Func<int>> fs = new();
    static void Chk(Action a, [System.Runtime.CompilerServices.CallerArgumentExpression("a")] string e = "") { a(); W(e.Length); }

    static void Main()
    {

        bool p = true, q = false; object o = 3;
        {
            switch (n)
            {
                case 0:
            /*@a*/if (B(p, "p"))
            {
                if (o is int t) { W(t); }
            }
                    break;
#if FOO
                case 1: t = 5; break;
#endif
            }
        }

    }
}
