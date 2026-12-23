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
        foreach (byte ba in new byte[] { 0, 1, 2, 4, 255 })
        foreach (byte bb in new byte[] { 0, 1, 2, 8 })
        {
            bool a = Unsafe.As<byte, bool>(ref Unsafe.AsRef(in ba)), b = Unsafe.As<byte, bool>(ref Unsafe.AsRef(in bb));
            /*@a*/if (a)
            {
                if (b)
                {
                    X.W("ab");
                }
            }
            /*@b*/if (a & b)
                if (a == b)
                    X.W("eq");
            /*@c*/if (a ^ b)
                if (a | b)
                    X.W("x");
            Console.WriteLine();
        }
    }
}
