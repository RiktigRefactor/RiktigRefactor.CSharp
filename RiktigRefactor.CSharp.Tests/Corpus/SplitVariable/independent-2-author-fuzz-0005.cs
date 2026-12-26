// ATTACK a1 seconda1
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
// ATTACK a16 seconda16
// ATTACK a17 seconda17
// ATTACK a18 seconda18
// ATTACK a19 seconda19
// ATTACK a20 seconda20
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
        if (In(0))
        {
            L(x);
            /*@a1*/x = y;
            L(x);
        }
        else
        {
            L(y);
            if (In(3))
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    /*@a3*/x = y;
                }
                /*@a4*/x = y;
            }
            else
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    /*@a6*/x = 4;
                }
                for (int i7 = 0; i7 < 3; i7++)
                {
                    /*@a8*/x = 1;
                    L(y);
                    /*@a9*/y = (In(2) ? y : x);
                }
                L(x);
                /*@a10*/y = y;
            }
            try
            {
                /*@a11*/x = x + 3;
                /*@a12*/y = y;
                /*@a13*/x = 7;
                if (In(3)) return;
            }
            finally
            {
                /*@a14*/y = 7;
                for (int i15 = 0; i15 < 3; i15++)
                {
                    L(y);
                }
                L(x);
                /*@a16*/y = 6;
            }
        }
        /*@a17*/x = 3;
        /*@a18*/x = 5;
        L(y);
        /*@a19*/y = 6;
        try
        {
            L(x);
            /*@a20*/y = (In(1) ? y : x);
        }
        catch (Exception)
        {
            L(x);
            try
            {
                L(y);
            }
            catch (Exception)
            {
                L(x);
                for (int i21 = 0; i21 < 3; i21++)
                {
                    /*@a22*/x = 6;
                    if (In(2)) throw new Exception();
                    L(y);
                    L(y);
                }
                L(y);
            }
            L(x);
        }
        for (int i23 = 0; i23 < 3; i23++)
        {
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
