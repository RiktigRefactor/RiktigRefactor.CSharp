// ATTACK a -
// ATTACK b -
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
        for (X.i = 0; X.i < 4; X.i++)
        {
            /*@a*/if (X.A())
            {
                if (X.B())
                {
                    X.S();
                }
            }
            /*@b*/if (X.A())
                if (X.B())
                    X.S(
                        m: "m" +
                           "n");
            Console.WriteLine();
        }
    }
}
