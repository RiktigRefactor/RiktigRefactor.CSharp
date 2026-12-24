// ATTACK v0 -
// ATTACK v1 -
// ATTACK v2 -
using System;
using System.Collections.Generic;
using System.Linq;


partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static int Line([System.Runtime.CompilerServices.CallerLineNumber] int l = 0) => 0;
    static string File([System.Runtime.CompilerServices.CallerFilePath] string f = "") => f;
    static string File2([System.Runtime.CompilerServices.CallerFilePath] string f = "", [System.Runtime.CompilerServices.CallerMemberName] string m = "") => System.IO.Path.GetFileName(f) + m;

    static void Main()
    {

        {
            bool p = true, q = true;
            /*@v0*/if (B(p, // c
                   "p"))
            {
                if (B(q, // d
                      "q"))
                {
                    W("x");
                }
            }
        }

        {
            bool p = true, q = false;
            /*@v1*/if (B(p, // c
                   "p"))
            {
                if (B(q, // d
                      "q"))
                {
                    W("x");
                }
            }
        }

        {
            bool p = false, q = true;
            /*@v2*/if (B(p, // c
                   "p"))
            {
                if (B(q, // d
                      "q"))
                {
                    W("x");
                }
            }
        }

    }
}
