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
// ATTACK a19 seconda19
// ATTACK a20 seconda20
// ATTACK a22 seconda22
// ATTACK a23 seconda23
// ATTACK a24 seconda24
// ATTACK a25 seconda25
// ATTACK a26 seconda26
// ATTACK a27 seconda27
// ATTACK a28 seconda28
// ATTACK a29 seconda29
// ATTACK a30 seconda30
// ATTACK a31 seconda31
// ATTACK a32 seconda32
// ATTACK a33 seconda33
// ATTACK a34 seconda34
// ATTACK a35 seconda35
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
        /*@a1*/x = x + 4;
        if (In(1))
        {
            switch (N(2))
            {
                case 0:
                    if (In(2))
                    {
                        L(x);
                        /*@a2*/x = (In(2) ? y : y);
                        /*@a3*/x = x;
                    }
                    else
                    {
                        L(x);
                        /*@a4*/y = 8;
                        L(x);
                    }
                    break;
                case 1:
                    if (In(1)) return;
                    if (G() > 40) break; goto case 0;
                default:
                    try
                    {
                        /*@a5*/x = 5;
                        L(y);
                        /*@a6*/y = 3;
                        /*@a7*/x = y;
                    }
                    catch (Exception)
                    {
                        L(y);
                        /*@a8*/y = y;
                        L(y);
                        L(x);
                    }
                    break;
            }
        }
        else
        {
            L(y);
            /*@a9*/x = y + 4;
            if (In(0)) throw new Exception();
            /*@a10*/x = y;
        }
        L(y);
        switch (N(0))
        {
            case 0:
                if (In(2))
                {
                    /*@a11*/y = x + 2;
                    if (In(3))
                    {
                        L(y);
                        L(y);
                        /*@a12*/y = y;
                    }
                    /*@a13*/y = (In(0) ? x : x);
                }
                else
                {
                    if (In(0)) throw new Exception();
                    /*@a14*/y = x;
                    L(x);
                }
                /*@a15*/x = 0;
                /*@a16*/x = (In(2) ? y : y);
                if (G() > 40) break; goto case 1;
            case 1:
                L(y);
                L(y);
                switch (N(1))
                {
                    case 0:
                        L(x);
                        L(x);
                        try
                        {
                            L(y);
                            L(y);
                        }
                        catch (Exception) when (W(y))
                        {
                            /*@a17*/x = y;
                        }
                        L(x);
                        break;
                    case 1:
                        if (In(3)) throw new Exception();
                        for (int i18 = 0; i18 < 3; i18++)
                        {
                            /*@a19*/x = 0;
                            L(y);
                            /*@a20*/y = (In(1) ? x : y);
                        }
                        for (int i21 = 0; i21 < 3; i21++)
                        {
                            L(x);
                            y += 7;
                            /*@a22*/x = x;
                            L(y);
                        }
                        if (In(2)) throw new Exception();
                        break;
                    default:
                        /*@a23*/y = 8;
                        if (In(2)) return;
                        L(x);
                        break;
                }
                /*@a24*/x = x;
                break;
            default:
                if (In(0))
                {
                    switch (N(3))
                    {
                        case 0:
                            L(y);
                            L(y);
                            L(x);
                            L(y);
                            if (G() > 40) break; goto case 1;
                        case 1:
                            /*@a25*/x = x + 3;
                            L(y);
                            break;
                        default:
                            /*@a26*/x = 1;
                            if (In(1)) throw new Exception();
                            if (In(0)) return;
                            if (G() > 40) break; goto case 1;
                    }
                    switch (N(0))
                    {
                        case 0:
                            L(y);
                            break;
                        case 1:
                            /*@a27*/x = x;
                            L(x);
                            /*@a28*/y = 8;
                            /*@a29*/x = (In(1) ? x : y);
                            break;
                        default:
                            /*@a30*/y = x;
                            /*@a31*/y = 8;
                            /*@a32*/y = x;
                            /*@a33*/y = x + 4;
                            if (G() > 40) break; goto case 1;
                    }
                    L(y);
                    if (In(2)) return;
                }
                if (G() > 40) break; goto case 1;
        }
        /*@a34*/x = y + 2;
        L(x);
        /*@a35*/x = (In(0) ? x : x);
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
