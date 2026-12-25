// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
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
        try
        {
            if (In(1))
            {
                /*@a1*/y = 8;
                /*@a2*/x = 6;
                /*@a3*/y = y;
            }
            /*@a4*/x = (In(3) ? y : x);
            /*@a5*/x = y;
        }
        catch (Exception)
        {
            /*@a6*/x = y;
            if (In(0))
            {
                L(y);
                /*@a7*/y = (In(3) ? y : x);
                try
                {
                    L(y);
                    L(x);
                    /*@a8*/y = 3;
                }
                catch (Exception)
                {
                    L(x);
                    L(x);
                    L(y);
                }
                if (In(1)) throw new Exception();
            }
            else
            {
                if (In(0)) throw new Exception();
                /*@a9*/x = 2;
                L(y);
            }
            try
            {
                if (In(3))
                {
                    L(y);
                    /*@a10*/x = (In(0) ? y : x);
                    L(y);
                    /*@a11*/y = 6;
                }
                else
                {
                    /*@a12*/y = 7;
                    L(y);
                }
                L(x);
                /*@a13*/x = 2;
            }
            finally
            {
                L(y);
                if (In(0)) throw new Exception();
                L(y);
                L(x);
            }
        }
        /*@a14*/y = 8;
        /*@a15*/x = y;
        /*@a16*/x = x;
        L(x);
        /*@a17*/x = y;
        /*@a18*/y = 3;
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
