// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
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
        /*@a1*/y = y + 4;
        /*@a2*/x = x;
        L(x);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (In(0))
            {
                /*@a4*/x = 0;
                L(x);
                /*@a5*/x = y;
            }
        }
        /*@a6*/y = x + 3;
        switch (N(2))
        {
            case 0:
                /*@a7*/x = x;
                L(x);
                break;
            case 1:
                /*@a8*/x = y + 4;
                /*@a9*/y = (In(1) ? x : y);
                /*@a10*/y = x + 1;
                for (int i11 = 0; i11 < 3; i11++)
                {
                    x += (In(2) ? x : y);
                    /*@a12*/y = 6;
                    if (In(1)) break;
                }
                break;
            default:
                if (In(0))
                {
                    L(y);
                    /*@a13*/y = 8;
                }
                else
                {
                    /*@a14*/x = 8;
                    L(x);
                    /*@a15*/y = x + 3;
                    /*@a16*/x = y;
                }
                try
                {
                    /*@a17*/y = 1;
                    if (In(0)) throw new Exception();
                    L(x);
                    /*@a18*/x = 7;
                }
                catch (Exception)
                {
                    L(x);
                    L(x);
                }
                y += x;
                if (In(1)) throw new Exception();
                break;
        }
        L(y);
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
