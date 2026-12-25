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
        if (In(1))
        {
            L(x);
        }
        else
        {
            /*@a1*/y = 2;
            /*@a2*/x = 1;
        }
        /*@a3*/y = y + 3;
        /*@a4*/y = y;
        /*@a5*/x = y;
        try
        {
            /*@a6*/y = y;
            L(x);
            if (In(0)) throw new Exception();
        }
        catch (Exception) when (W(x))
        {
            /*@a7*/y = x + 1;
            /*@a8*/x = x + 2;
            /*@a9*/y = y + 1;
            if (In(1))
            {
                if (In(3)) throw new Exception();
            }
        }
        finally
        {
            L(y);
            L(x);
            L(y);
            L(y);
        }
        if (In(0))
        {
            /*@a10*/x = 8;
            /*@a11*/y = y + 1;
        }
        else
        {
            if (In(0)) throw new Exception();
            /*@a12*/x = y + 3;
        }
        /*@a13*/x = y;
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
