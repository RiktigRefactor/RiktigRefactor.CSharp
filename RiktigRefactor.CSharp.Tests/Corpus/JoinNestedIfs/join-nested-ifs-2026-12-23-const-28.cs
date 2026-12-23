// ATTACK a -
// ATTACK b -
// ATTACK c -
#pragma warning disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class X
{
    public static int i;
    public static bool Yes() => Environment.TickCount64 != -5;
    public static bool A() { Console.Write("A "); return (i & 1) != 0; }
    public static bool B() { Console.Write("B "); return (i & 2) != 0; }
    public static void S() { Console.Write("S "); }
    public static T Show<T>(T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("<" + e + ">"); return v; }
    public static T Ext<T>(this T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("ext<" + e + ">"); return v; }
    public static void Run(Action v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("run<" + e + ">"); for (i = 0; i < 4; i++) { v(); Console.WriteLine(); } }
    public static void Plain(Action v) { for (i = 0; i < 4; i++) { v(); Console.WriteLine(); } }
}
enum E { A, B = A }
class P
{
    const bool K = true, KF = false; static readonly bool RO = true;
    static bool Never() { Console.Write("never "); return true; }
    static void Main()
    {
        const bool LK = true;
        for (X.i = 0; X.i < 4; X.i++)
        {
            bool a = X.A(), b = X.B();
            int y;
            /*@a*/if (typeof(int) == typeof(int)) { if (b) { X.S(); y = 1; } }
            /*@b*/if (a) { if (typeof(int) == typeof(int)) { X.S(); y = 2; } }
            /*@c*/if (typeof(int) == typeof(int))
                if (typeof(int) == typeof(int))
                    X.S();
            if (a) y = 0; else y = 3;
            Console.Write(y);
            Console.WriteLine();
        }
    }
}
