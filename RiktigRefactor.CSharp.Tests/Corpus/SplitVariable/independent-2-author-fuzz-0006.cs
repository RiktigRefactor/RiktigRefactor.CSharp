// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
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
// ATTACK a20 seconda20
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
        switch (N(0))
        {
            case 0:
                if (In(2)) throw new Exception();
                L(x);
                /*@a1*/x = 3;
                break;
            case 1:
                /*@a2*/x = 4;
                /*@a3*/y = (In(0) ? y : x);
                if (In(2)) return;
                if (In(3))
                {
                    if (In(2)) return;
                    /*@a4*/x = 3;
                }
                else
                {
                    /*@a5*/x = x + 2;
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        /*@a7*/x = (In(2) ? y : y);
                        L(x);
                    }
                    try
                    {
                        L(y);
                        /*@a8*/x = 4;
                        /*@a9*/x = x;
                    }
                    catch (Exception) when (W(x = x))
                    {
                        /*@a10*/y = (In(0) ? y : y);
                        /*@a11*/x = 0;
                        /*@a12*/x = y;
                    }
                    finally
                    {
                        /*@a13*/x = (In(3) ? y : y);
                    }
                    switch (N(0))
                    {
                        case 0:
                            x += x;
                            L(x);
                            L(x);
                            break;
                        case 1:
                            L(x);
                            L(x);
                            x += x;
                            L(x);
                            break;
                        default:
                            /*@a14*/y = 2;
                            break;
                    }
                }
                break;
            default:
                /*@a15*/y = y;
                /*@a16*/y = x;
                /*@a17*/x = x;
                L(y);
                break;
        }
        /*@a18*/x = y;
        if (In(0)) throw new Exception();
        /*@a19*/y = 6;
        /*@a20*/x = x;
        L(x);
        L(y);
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
