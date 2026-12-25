// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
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
        L(x);
        L(x);
        /*@a1*/x = 8;
        if (In(0)) throw new Exception();
        try
        {
            /*@a2*/x = y + 4;
            for (int i3 = 0; i3 < 3; i3++)
            {
                /*@a4*/x = y + 1;
                switch (N(0))
                {
                    case 0:
                        L(y);
                        break;
                    case 1:
                        L(y);
                        /*@a5*/x = x;
                        L(x);
                        break;
                    default:
                        /*@a6*/x = y + 2;
                        L(x);
                        break;
                }
            }
            /*@a7*/y = y;
            /*@a8*/y = x;
        }
        catch (Exception) when (W(y))
        {
            L(x);
            try
            {
                y += 2;
            }
            catch (Exception)
            {
                /*@a9*/x = y;
            }
        }
        /*@a10*/x = 2;
        L(x);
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
