// ATTACK a0 -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class X
{
    public static bool Yes() => Environment.TickCount64 != -5;
    public static T Show<T>(T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("<" + e + ">=" + v); return v; }
    public static T Ext<T>(this T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("ext<" + e + ">"); return v; }
    public static void P(string s) { Console.WriteLine("[" + s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t") + "]"); }
}
class C { }
static class CE { public static C Where(this C c, Func<int, bool> f, [CallerArgumentExpression(nameof(c))] string e = "", [CallerArgumentExpression(nameof(f))] string e2 = "") { Console.WriteLine("where<" + e + "|" + e2 + ">"); return c; }
 public static C Select(this C c, Func<int, int> f, [CallerArgumentExpression(nameof(c))] string e = "", [CallerArgumentExpression(nameof(f))] string e2 = "") { Console.WriteLine("select<" + e + "|" + e2 + ">"); return c; } }
class P
{
    static int a = 1, b = 2;
    static void Main()
    {
        /*@a0*//*@a0w*/if (X.Yes())
        {
            if (X.Yes())
            {
                var r = from v in new C() ??
                    new C()
                    where v >
                    0
                    select v +
                    1;
            }
        }
    }
}
