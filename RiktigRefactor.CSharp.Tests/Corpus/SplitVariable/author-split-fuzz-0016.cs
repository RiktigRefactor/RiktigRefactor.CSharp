// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a11 seconda11
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a15 seconda15
// ATTACK a16 seconda16
// ATTACK a18 seconda18
// ATTACK a20 seconda20
// ATTACK a21 seconda21
// ATTACK a22 seconda22
// ATTACK a23 seconda23
// ATTACK a24 seconda24
// ATTACK a25 seconda25
// ATTACK a27 seconda27
// ATTACK a28 seconda28
// ATTACK a29 seconda29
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
        /*@a1*/y = 4;
        try
        {
            L(x);
            L(y);
            /*@a2*/y = y;
            for (int i3 = 0; i3 < 3; i3++)
            {
                /*@a4*/x = x + 1;
                try
                {
                    L(x);
                    L(y);
                    /*@a5*/y = 2;
                }
                finally
                {
                    L(y);
                    L(y);
                    L(y);
                }
                /*@a6*/x = (In(2) ? x : y);
            }
        }
        catch (Exception) when (W(y))
        {
            L(y);
        }
        x += 5;
        for (int i7 = 0; i7 < 3; i7++)
        {
            try
            {
                /*@a8*/x = x + 3;
                L(x);
            }
            catch (Exception)
            {
                if (In(1))
                {
                    /*@a9*/x = x;
                }
                else
                {
                    /*@a10*/y = 4;
                }
            }
            /*@a11*/x = y;
        }
        lab12:
        L(x);
        /*@a13*/x = 2;
        switch (N(1))
        {
            case 0:
                switch (N(3))
                {
                    case 0:
                        L(x);
                        x += y;
                        L(x);
                        /*@a14*/y = (In(0) ? x : x);
                        if (G() > 40) break; goto case 1;
                    case 1:
                        /*@a15*/x = y + 3;
                        L(x);
                        /*@a16*/x = y;
                        break;
                    default:
                        y += (In(2) ? y : y);
                        break;
                }
                for (int i17 = 0; i17 < 3; i17++)
                {
                    L(y);
                    if (In(2)) throw new Exception();
                    L(x);
                    /*@a18*/y = 6;
                }
                for (int i19 = 0; i19 < 3; i19++)
                {
                    /*@a20*/x = y;
                    L(y);
                    L(y);
                    /*@a21*/y = (In(2) ? y : x);
                }
                /*@a22*/x = (In(3) ? y : x);
                break;
            case 1:
                if (In(3))
                {
                    /*@a23*/x = y;
                    y += y;
                    /*@a24*/x = 5;
                }
                break;
            default:
                /*@a25*/x = y + 2;
                lab26:
                L(y);
                L(x);
                L(x);
                L(y);
                if (G() < 30 && In(2)) goto lab26;
                break;
        }
        /*@a27*/y = 5;
        if (G() < 30 && In(1)) goto lab12;
        /*@a28*/x = y;
        /*@a29*/x = x;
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
