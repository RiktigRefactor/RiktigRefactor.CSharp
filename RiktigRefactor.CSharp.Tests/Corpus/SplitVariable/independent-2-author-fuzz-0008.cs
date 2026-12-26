// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a11 seconda11
using System;
class P
{
    static int bits, g, steps;
    static bool In(int i) => (bits & (1 << (i + g++ % 2))) != 0;
    [System.Diagnostics.Conditional("NEVER")] static void T(int v) => L("T" + v);
    static void H(bool on, [System.Runtime.CompilerServices.InterpolatedStringHandlerArgument("on")] Handler h) => L("H" + h.S);
    [System.Runtime.CompilerServices.InterpolatedStringHandler]
    public struct Handler { public string S; public Handler(int a, int b, bool on, out bool ok) { S = ""; ok = on; } public void AppendLiteral(string s) => S += s; public void AppendFormatted<Q>(Q q) => S += q; }
    static int N(int i) => (bits >> i) % 3;
    static int G() => g++;
    static bool W(int v) { L("w" + v); return v % 2 == 0; }
    static void L(object o) { if (++steps > 300) throw new OperationCanceledException(); Console.Write(o + " "); }
    static void Run()
    {
        int x = 0;
        int y = 1;
        L(y);
        /*@a1*/y = (In(2) ? y : x);
        /*@a2*/x = 3;
        /*@a3*/y = (In(1) ? y : y);
        /*@a4*/y = 7;
        if (In(1))
        {
            /*@a5*/y = y;
        }
        else
        {
            /*@a6*/y = (In(2) ? y : y);
            L(y);
            L(y);
            L(x);
        }
        if (In(2))
        {
            for (int i7 = 0; i7 < 3; i7++)
            {
                try
                {
                    /*@a8*/y = 5;
                    L(y);
                }
                catch (Exception) when (W(x))
                {
                    /*@a9*/y = x;
                    /*@a10*/x = x;
                    /*@a11*/y = y;
                    L(y);
                }
                catch
                {
                    L(y);
                }
            }
            L(y);
        }
        L(x);
        L(y);
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0;
            try { Run(); } catch (Exception e) { Console.Write(e.GetType().Name); }
            Console.WriteLine();
        }
    }
}
