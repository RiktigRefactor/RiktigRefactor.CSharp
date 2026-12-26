// ATTACK a2 seconda2
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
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
        for (int i1 = 0; i1 < 3; i1++)
        {
            L(y);
            /*@a2*/y = 4;
            L(x);
            lab3:
            L(x);
            if (In(3)) throw new Exception();
            try
            {
                /*@a4*/x = x;
                L(y);
                L(y);
                L(x);
            }
            catch (Exception)
            {
                /*@a5*/y = 4;
                /*@a6*/y = 7;
            }
            if (G() < 30 && In(0)) goto lab3;
        }
        if (In(0)) return;
        if (In(2)) throw new Exception();
        /*@a7*/x = 8;
        if (In(1))
        {
            L(x);
            L(y);
        }
        /*@a8*/y = (In(2) ? y : y);
        if (In(3))
        {
            /*@a9*/x = 0;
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
