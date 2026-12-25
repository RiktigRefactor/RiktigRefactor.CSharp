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
            try
            {
                if (In(1)) throw new Exception();
                for (int i1 = 0; i1 < 3; i1++)
                {
                    /*@a2*/x = x;
                    L(y);
                    /*@a3*/y = 3;
                    /*@a4*/y = x;
                }
                /*@a5*/x = 2;
            }
            finally
            {
                L(y);
                lab6:
                L(x);
                L(x);
                if (G() < 30 && In(0)) goto lab6;
                L(y);
            }
        }
        catch (Exception) when (W(y))
        {
            /*@a7*/x = x;
            L(y);
        }
        finally
        {
            /*@a8*/x = y + 4;
            L(x);
            /*@a9*/y = 4;
            /*@a10*/y = (In(3) ? y : x);
        }
        L(y);
        /*@a11*/y = 1;
        /*@a12*/y = 5;
        L(y);
        if (In(2)) throw new Exception();
        if (In(2)) throw new Exception();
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
