// ATTACK a1 seconda1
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
// ATTACK a23 seconda23
// ATTACK a24 seconda24
// ATTACK a25 seconda25
// ATTACK a26 seconda26
// ATTACK a27 seconda27
// ATTACK a28 seconda28
// ATTACK a29 seconda29
// ATTACK a31 seconda31
// ATTACK a32 seconda32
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
            /*@a1*/x = (In(1) ? y : x);
            L(x);
            if (In(2)) throw new Exception();
            for (int i2 = 0; i2 < 3; i2++)
            {
                L(x);
                /*@a3*/y = x;
                x += 3;
            }
        }
        catch (Exception)
        {
            if (In(0))
            {
                /*@a4*/x = 1;
            }
            else
            {
                /*@a5*/x = y;
                if (In(1))
                {
                    /*@a6*/x = 2;
                    L(x);
                    L(y);
                    if (In(3)) throw new Exception();
                }
                /*@a7*/x = (In(3) ? x : x);
            }
            L(x);
            /*@a8*/y = y;
            L(x);
        }
        finally
        {
            if (In(1))
            {
                x += (In(3) ? y : x);
                /*@a9*/x = x;
            }
            else
            {
                lab10:
                L(x);
                y += x;
                L(x);
                if (G() < 30 && In(2)) goto lab10;
            }
            /*@a11*/x = y;
            /*@a12*/y = x;
            /*@a13*/y = 4;
        }
        /*@a14*/y = 2;
        try
        {
            /*@a15*/x = (In(0) ? y : x);
            L(y);
            /*@a16*/x = y;
        }
        finally
        {
            switch (N(3))
            {
                case 0:
                    try
                    {
                        L(y);
                    }
                    finally
                    {
                        L(y);
                        L(x);
                    }
                    /*@a17*/y = 4;
                    L(x);
                    L(x);
                    break;
                case 1:
                    try
                    {
                        L(y);
                        L(x);
                        L(x);
                        L(x);
                    }
                    catch (Exception)
                    {
                        /*@a18*/y = x + 4;
                    }
                    /*@a19*/x = (In(1) ? x : x);
                    /*@a20*/y = y;
                    if (G() > 40) break; goto case 0;
                default:
                    /*@a21*/y = y + 3;
                    /*@a22*/y = y;
                    /*@a23*/y = x;
                    if (G() > 40) break; goto case 1;
            }
            /*@a24*/y = 6;
            /*@a25*/y = (In(3) ? y : y);
            /*@a26*/y = 3;
        }
        /*@a27*/x = y;
        try
        {
            L(y);
            /*@a28*/x = y;
            L(x);
            if (In(0)) return;
        }
        finally
        {
            /*@a29*/x = (In(2) ? x : y);
            switch (N(3))
            {
                case 0:
                    for (int i30 = 0; i30 < 3; i30++)
                    {
                        if (In(1)) throw new Exception();
                    }
                    if (G() > 40) break; goto case 1;
                case 1:
                    try
                    {
                        /*@a31*/x = 1;
                        L(x);
                        L(x);
                        y += (In(3) ? x : y);
                    }
                    finally
                    {
                        L(y);
                    }
                    if (In(0))
                    {
                        L(x);
                        L(y);
                    }
                    L(y);
                    L(y);
                    if (G() > 40) break; goto case 0;
                default:
                    /*@a32*/y = 0;
                    break;
            }
            for (int i33 = 0; i33 < 3; i33++)
            {
                lab34:
                L(y);
                L(x);
                if (G() < 30 && In(3)) goto lab34;
            }
            L(x);
        }
        L(y);
        if (In(2)) return;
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
