// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class X
{
    public static int i;
    public static bool Yes() => Environment.TickCount64 != -5;
    public static bool A() { Console.Write("A "); return (i & 1) != 0; }
    public static bool B() { Console.Write("B "); return (i & 2) != 0; }
    public static void S([CallerLineNumber] int line = 0, [CallerFilePath] string f = "", [CallerMemberName] string m = "") { Console.Write("S@" + m + " "); }
    public static void W(object o) { Console.Write(o + " "); }
}
class P
{
    static unsafe void Main()
    {
        object o = 1; bool b = X.Yes();
        /*@a*/if (o is int?)
        {
            if (b)
                X.W("a");
        }
        /*@b*/if (b)
        {
            if (o is int?)
                X.W("b");
        }
        /*@c*/if (o is int? || o is string)
            if (o is System.Collections.Generic.List<int> == false)
                X.W("c");
    }
}
