// ATTACK a -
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
struct Conv { public bool v; public Conv(bool v) { this.v = v; } public static implicit operator bool(Conv c) { Console.Write("conv "); return c.v; } }
struct TF { public bool v; public TF(bool v) { this.v = v; } public static bool operator true(TF c) { Console.Write("true "); return c.v; } public static bool operator false(TF c) { Console.Write("false "); return !c.v; } public static TF operator &(TF a, TF b) { Console.Write("and "); return new TF(a.v & b.v); } public static TF operator |(TF a, TF b) { Console.Write("or "); return new TF(a.v | b.v); } }
struct Both { public bool v; public Both(bool v) { this.v = v; } public static implicit operator bool(Both c) { Console.Write("conv "); return c.v; } public static implicit operator Both(bool c) { Console.Write("from "); return new Both(c); } public static bool operator true(Both c) { Console.Write("true "); return c.v; } public static bool operator false(Both c) { Console.Write("false "); return !c.v; } public static Both operator &(Both a, Both b) { Console.Write("and "); return new Both(a.v & b.v); } }
struct Odd { public bool v; public Odd(bool v) { this.v = v; } public static implicit operator bool(Odd c) { Console.Write("conv "); return c.v; } public static bool operator &(bool a, Odd b) { Console.Write("oddand "); return a & b.v; } }
class P
{
    static void Main()
    {
        for (X.i = 0; X.i < 4; X.i++)
        {
            bool a = X.A(), b = X.B(); dynamic da = a, db = b; object oa = a; bool? na = a, nn = null;
            /*@a*/if (Object.Equals(da, true)) { if (object.ReferenceEquals(db, db)) X.S(); }
            Console.WriteLine();
        }
        static bool Id(bool q) => q;
    }
}
