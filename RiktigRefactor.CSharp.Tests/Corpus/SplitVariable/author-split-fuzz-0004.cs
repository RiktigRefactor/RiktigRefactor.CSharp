// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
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
// ATTACK a23 seconda23
// ATTACK a24 seconda24
// ATTACK a25 seconda25
// ATTACK a26 seconda26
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
        /*@a1*/x = (In(1) ? x : y);
        /*@a2*/x = y + 2;
        for (int i3 = 0; i3 < 3; i3++)
        {
            /*@a4*/x = 4;
            L(x);
        }
        L(y);
        L(y);
        /*@a5*/x = 8;
        switch (N(3))
        {
            case 0:
                for (int i6 = 0; i6 < 3; i6++)
                {
                    if (In(1)) continue;
                    L(y);
                    /*@a7*/y = 0;
                    /*@a8*/y = (In(2) ? y : x);
                }
                L(x);
                if (G() > 40) break; goto case 1;
            case 1:
                /*@a9*/y = x;
                /*@a10*/x = y;
                for (int i11 = 0; i11 < 3; i11++)
                {
                    /*@a12*/y = 5;
                    /*@a13*/y = x;
                    /*@a14*/y = x;
                    L(y);
                }
                break;
            default:
                try
                {
                    if (In(1)) throw new Exception();
                    /*@a15*/x = y;
                }
                catch (Exception)
                {
                    /*@a16*/y = x + 3;
                    /*@a17*/y = 7;
                }
                try
                {
                    if (In(0))
                    {
                        L(x);
                        L(x);
                    }
                    try
                    {
                        L(x);
                        /*@a18*/x = x + 4;
                        /*@a19*/y = x;
                    }
                    catch (Exception) when (W(x))
                    {
                        L(y);
                        /*@a20*/x = (In(2) ? y : x);
                    }
                }
                finally
                {
                    /*@a21*/x = y;
                }
                for (int i22 = 0; i22 < 3; i22++)
                {
                    if (In(2))
                    {
                        if (In(1)) break;
                        L(y);
                        L(x);
                    }
                    switch (N(3))
                    {
                        case 0:
                            /*@a23*/y = x;
                            L(y);
                            if (In(2)) return;
                            if (G() > 40) break; goto case 1;
                        case 1:
                            L(x);
                            L(x);
                            if (In(1)) return;
                            break;
                        default:
                            /*@a24*/x = 6;
                            break;
                    }
                    /*@a25*/y = x;
                    /*@a26*/y = y;
                }
                x += 0;
                if (G() > 40) break; goto case 1;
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
