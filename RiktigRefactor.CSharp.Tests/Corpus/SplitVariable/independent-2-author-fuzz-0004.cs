// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a11 seconda11
// ATTACK a12 seconda12
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a15 seconda15
// ATTACK a16 seconda16
// ATTACK a17 seconda17
// ATTACK a18 seconda18
// ATTACK a19 seconda19
// ATTACK a22 seconda22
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
        try
        {
            L(y);
            /*@a1*/y = 0;
        }
        catch (Exception)
        {
            /*@a2*/x = (In(3) ? x : x);
            /*@a3*/x = 3;
            if (In(3))
            {
                L(x);
                L(x);
                L(y);
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H(In(0), $"{y = 3} {x}");
                }
            }
            L(x);
        }
        if (In(2)) throw new Exception();
        if (In(0)) return;
        /*@a5*/y = y + 2;
        L(y);
        switch (N(3))
        {
            case 0:
                try
                {
                    L(y);
                    /*@a6*/y = 8;
                    /*@a7*/x = (In(0) ? y : x);
                    /*@a8*/x = 7;
                }
                catch (Exception)
                {
                    L(y);
                    /*@a9*/y = 4;
                    /*@a10*/x = x;
                }
                finally
                {
                    x += y + 4;
                    /*@a11*/y = (In(2) ? x : y);
                }
                /*@a12*/y = (In(2) ? x : x);
                try
                {
                    L(x);
                    /*@a13*/x = 1;
                }
                finally
                {
                    /*@a14*/y = 0;
                    /*@a15*/x = x;
                    H(In(2), $"{x = (In(0) ? y : y)} {x}");
                }
                if (G() > 40) break; goto case 1;
            case 1:
                /*@a16*/x = (In(3) ? x : x);
                L(x);
                /*@a17*/x = y + 1;
                /*@a18*/x = x;
                break;
            default:
                /*@a19*/y = x;
                for (int i20 = 0; i20 < 3; i20++)
                {
                    for (int i21 = 0; i21 < 3; i21++)
                    {
                        L(y);
                        L($"{x = 4} {x}");
                    }
                }
                /*@a22*/y = y;
                if (G() > 40) break; goto case 1;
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
