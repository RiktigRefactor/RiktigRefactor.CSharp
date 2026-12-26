// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a6 seconda6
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
// ATTACK a21 seconda21
// ATTACK a22 seconda22
// ATTACK a23 seconda23
// ATTACK a24 seconda24
// ATTACK a25 seconda25
// ATTACK a26 seconda26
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
            L(x);
            L(y);
            /*@a2*/y = x + 4;
            L(x);
        }
        if (In(2)) throw new Exception();
        /*@a3*/x = x + 3;
        /*@a4*/y = y;
        L(y);
        try
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                /*@a6*/x = 8;
                for (int i7 = 0; i7 < 3; i7++)
                {
                    L(x);
                    /*@a8*/y = (In(3) ? y : x);
                    L(y);
                    /*@a9*/x = y + 3;
                }
                L(y);
                /*@a10*/y = y + 3;
            }
        }
        finally
        {
            /*@a11*/y = (In(1) ? x : y);
            L(x);
            L(y);
            /*@a12*/x = 2;
        }
        try
        {
            /*@a13*/y = 1;
            try
            {
                L(x);
                L(x);
                /*@a14*/x = (In(0) ? x : y);
            }
            catch (Exception) when ((y = 5) > 4)
            {
                L(y);
                switch (N(0))
                {
                    case 0:
                        /*@a15*/y = x + 3;
                        L(y);
                        /*@a16*/y = 5;
                        /*@a17*/y = y + 2;
                        if (G() > 40) break; goto case 1;
                    case 1:
                        /*@a18*/x = x;
                        /*@a19*/x = y + 3;
                        if (G() > 40) break; goto case 0;
                    default:
                        if (In(1)) return;
                        L(x);
                        /*@a20*/y = (In(3) ? y : y);
                        L(x);
                        break;
                }
            }
            catch
            {
                /*@a21*/x = x;
                L(x);
            }
            /*@a22*/x = y;
            L(x);
        }
        catch (Exception) when (W(x))
        {
            /*@a23*/y = 6;
            L(y);
        }
        catch
        {
            /*@a24*/x = y;
            /*@a25*/y = x;
            /*@a26*/x = (In(0) ? x : x);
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
