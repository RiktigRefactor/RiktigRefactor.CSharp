// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Linq;

class MyAttribute : Attribute { public string V; public MyAttribute(string v) { V = v; } }
partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static void S(string s) { var sb = new System.Text.StringBuilder(); foreach (var c in s) sb.Append(c < 33 || c > 126 ? "\\u" + ((int)c).ToString("x4") : c.ToString()); Console.WriteLine(sb); }
    static int n = 1;

    static void Main()
    {
        bool p = true, q = true;
        {
            /*@a*/if (p)
            {
                if (q)
                {
                    S(n switch
                    {
                        1 => @"a
                    b",
                        _ => "z"
                    });
                }
            }
        }
        {
            /*@b*/if (p)
                if (q)
                {
                    S(n switch
                    {
                        1 => @"a
                    b",
                        _ => "z"
                    });
                }
        }
        {
            /*@c*/if (p)
            {
                if (q)
                    S(n switch
                    {
                        1 => @"a
                    b",
                        _ => "z"
                    });
            }
        }
        {
            /*@d*/if (p) {
                if (q) {
                    S(n switch
                    {
                        1 => @"a
                    b",
                        _ => "z"
                    });
                } }
        }

    }
}
