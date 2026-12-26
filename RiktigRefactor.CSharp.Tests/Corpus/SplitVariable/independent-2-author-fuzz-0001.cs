// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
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
// ATTACK a24 seconda24
// ATTACK a25 seconda25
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
        try
        {
            /*@a1*/x = x;
        }
        finally
        {
            if (In(1))
            {
                L(y);
                if (In(3))
                {
                    L(x);
                }
                else
                {
                    L(y);
                }
            }
            else
            {
                /*@a2*/y = x + 2;
                /*@a3*/x = 5;
                try
                {
                    L(x);
                    L(x);
                    L(x);
                    L(x);
                }
                catch (Exception)
                {
                    L(y);
                }
                /*@a4*/x = 1;
            }
            /*@a5*/x = 8;
            if (In(3))
            {
                L(x);
                L(y);
                /*@a6*/y = 0;
                L(x);
            }
            else
            {
                /*@a7*/x = x;
                if (In(1))
                {
                    L(y);
                }
                else
                {
                    L(y);
                    /*@a8*/y = y + 1;
                    L(y);
                    /*@a9*/x = y + 4;
                }
            }
            lab10:
            L(y);
            switch (N(3))
            {
                case 0:
                    /*@a11*/y = (In(0) ? y : x);
                    /*@a12*/x = 8;
                    /*@a13*/x = x;
                    break;
                case 1:
                    if (In(2)) throw new Exception();
                    /*@a14*/y = 1;
                    break;
                default:
                    L(x + (x = x));
                    /*@a15*/y = 5;
                    L(x);
                    L(y);
                    if (G() > 40) break; goto case 1;
            }
            if (In(1))
            {
                L(x);
                L(y);
                L($"{y = x} {y}");
                /*@a16*/x = (In(3) ? y : y);
            }
            try
            {
                if (In(2)) throw new Exception();
            }
            catch (Exception)
            {
                L(y);
                L(y);
            }
            finally
            {
                L(y);
            }
            switch (N(0))
            {
                case 0:
                    L(y);
                    if (In(0)) throw new Exception();
                    L(y);
                    /*@a17*/y = x;
                    break;
                case 1:
                    /*@a18*/y = x;
                    /*@a19*/y = y;
                    /*@a20*/x = (In(1) ? y : x);
                    break;
                default:
                    L(y);
                    L(y);
                    /*@a21*/x = (In(0) ? y : y);
                    L(x);
                    break;
            }
            if (G() < 30 && In(2)) goto lab10;
        }
        L(y);
        L(x);
        try
        {
            L(x);
            if (In(1)) throw new Exception();
            /*@a22*/x = 0;
        }
        finally
        {
            L(y);
        }
        H(In(3), $"{y = 4} {x}");
        for (int i23 = 0; i23 < 3; i23++)
        {
            if (In(3)) return;
            /*@a24*/y = x + 3;
        }
        /*@a25*/x = y;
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
