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
// ATTACK a21 seconda21
// ATTACK a22 seconda22
// ATTACK a23 seconda23
// ATTACK a24 seconda24
// ATTACK a25 seconda25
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
        y += x;
        L(x);
        L(x);
        /*@a1*/x = x + 4;
        /*@a2*/y = 8;
        if (In(0))
        {
            L(y);
        }
        else
        {
            /*@a3*/x = x;
            if (In(1))
            {
                try
                {
                    L(y);
                    L(y);
                }
                catch (Exception)
                {
                    L(x);
                    /*@a4*/x = 8;
                    L(x);
                    /*@a5*/y = (In(0) ? x : x);
                }
                for (int i6 = 0; i6 < 3; i6++)
                {
                    /*@a7*/x = 8;
                    /*@a8*/x = (In(3) ? y : y);
                    if (In(3)) return;
                    /*@a9*/x = 7;
                }
                /*@a10*/y = y;
            }
            else
            {
                /*@a11*/x = y;
            }
            L(x);
        }
        try
        {
            L(y);
            L(x);
            /*@a12*/x = y;
            /*@a13*/x = 1;
        }
        catch (Exception)
        {
            /*@a14*/x = y;
            try
            {
                /*@a15*/y = x;
                /*@a16*/x = 7;
            }
            catch (Exception)
            {
                try
                {
                    /*@a17*/x = y;
                }
                catch (Exception) when (W(x))
                {
                    L(x);
                }
                finally
                {
                    L(y);
                    /*@a18*/x = y;
                    L(y);
                }
                /*@a19*/x = x;
            }
            /*@a20*/y = 8;
            /*@a21*/x = 6;
        }
        finally
        {
            if (In(2))
            {
                x += 7;
                if (In(3))
                {
                    L(y);
                    /*@a22*/y = (In(2) ? x : x);
                    x += 2;
                    L(x);
                }
                else
                {
                    L(y);
                    L(y);
                    L(x);
                    /*@a23*/x = x;
                }
            }
            if (In(2))
            {
                /*@a24*/y = (In(0) ? x : x);
                if (In(2)) throw new Exception();
                /*@a25*/x = y;
                L(y);
            }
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
