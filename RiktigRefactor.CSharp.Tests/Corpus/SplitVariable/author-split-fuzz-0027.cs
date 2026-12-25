// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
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
// ATTACK a23 seconda23
// ATTACK a24 seconda24
using System;
class P
{
    static int bits, g, steps;
    static bool In(int i) => (bits & (1 << (i + g++ % 2))) != 0;
    static int N(int i) => (bits >> i) % 3;
    static int G() => g++;
    static bool W(int v) { L("w" + v); return v % 2 == 0; }
    static void L(object o) { if (++steps > 300) throw new OperationCanceledException(); Console.Write(o + " "); }
    static void Run()
    {
        int x = 0;
        int y = 1;
        L(y);
        L(y);
        /*@a1*/y = 6;
        /*@a2*/y = y;
        try
        {
            /*@a3*/y = 0;
            /*@a4*/y = (In(3) ? x : x);
            /*@a5*/x = 5;
            /*@a6*/y = 7;
        }
        finally
        {
            if (In(2)) throw new Exception();
            L(x);
            lab7:
            L(y);
            /*@a8*/x = (In(2) ? y : y);
            L(x);
            L(y);
            if (G() < 30 && In(3)) goto lab7;
        }
        try
        {
            L(y);
            if (In(1)) return;
        }
        finally
        {
            try
            {
                /*@a9*/x = x;
                if (In(0)) throw new Exception();
            }
            catch (Exception) when (W(y))
            {
                L(y);
                L(x);
            }
            lab10:
            L(x);
            /*@a11*/y = 8;
            try
            {
                L(y);
                y += 2;
                /*@a12*/y = (In(2) ? x : y);
                L(x);
            }
            catch (Exception)
            {
                L(x);
                L(x);
                /*@a13*/x = 6;
                /*@a14*/x = (In(0) ? y : x);
            }
            if (G() < 30 && In(3)) goto lab10;
            /*@a15*/x = x + 2;
            try
            {
                /*@a16*/y = y;
                /*@a17*/y = 5;
                /*@a18*/x = x;
            }
            finally
            {
                L(y);
                try
                {
                    /*@a19*/y = y;
                    if (In(1)) throw new Exception();
                    L(x);
                    /*@a20*/y = x;
                }
                catch (Exception)
                {
                    L(x);
                    /*@a21*/y = y;
                    /*@a22*/y = x + 2;
                }
                /*@a23*/x = (In(3) ? x : x);
                /*@a24*/x = y;
            }
        }
        L(x);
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
