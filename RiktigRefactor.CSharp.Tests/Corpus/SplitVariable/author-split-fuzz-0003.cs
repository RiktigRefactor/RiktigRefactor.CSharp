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
        /*@a1*/x = 4;
        if (In(0))
        {
            L(y);
        }
        else
        {
            L(y);
            if (In(2))
            {
                if (In(0)) return;
                /*@a2*/x = 3;
                /*@a3*/x = 3;
            }
            else
            {
                L(y);
                /*@a4*/y = 4;
                L(y);
                L(y);
            }
            L(x);
        }
        L(x);
        try
        {
            if (In(0))
            {
                L(y);
                /*@a5*/x = x;
                L(x);
            }
            /*@a6*/x = 3;
            /*@a7*/x = 4;
            /*@a8*/x = y + 2;
        }
        finally
        {
            /*@a9*/x = y + 1;
        }
        /*@a10*/y = 4;
        if (In(0)) return;
        if (In(0))
        {
            L(x);
            try
            {
                /*@a11*/y = y + 3;
                y += 5;
                L(x);
                L(x);
            }
            catch (Exception)
            {
                L(y);
                if (In(3)) return;
            }
            L(x);
        }
        else
        {
            L(x);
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
