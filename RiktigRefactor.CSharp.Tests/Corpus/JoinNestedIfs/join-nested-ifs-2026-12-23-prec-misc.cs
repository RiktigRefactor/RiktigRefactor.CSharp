// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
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
        try
        {
            int n = X.i; int[] arr = { 1, 2, 3 }; bool? nb = n > 1 ? true : null; bool f = false;
            /*@a*/if (arr[^1] > n)
            {
                if (arr[..2].Length == 2 ? X.A() : X.B())
                    X.W("a");
            }
            /*@b*/if (nb ?? throw new Exception("no") ? X.A() : X.B())
            {
                if (f = n > 2)
                    X.W("b");
            }
            /*@c*/if ((f, n) is (false, > 0) && X.A())
                if (n is 1 or 3 || X.B())
                    X.W("c");
            /*@d*/if (stackalloc int[2] { n, 1 } is [> 0, ..])
                if (new { V = n } is { V: > 1 } == X.B())
                    X.W("d");
            /*@e*/if (sizeof(int) == n + 1 || typeof(int).IsValueType)
                if (default(int) != n && !(n is 2))
                    X.W("e");
            /*@f*/if (n > 0 ? true : X.A())
                if (n > 1 ? X.B() : false)
                    X.W("f");
            Console.WriteLine();
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }
}
