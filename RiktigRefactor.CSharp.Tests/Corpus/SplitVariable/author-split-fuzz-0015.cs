// ATTACK a2 seconda2
// ATTACK a4 seconda4
// ATTACK a5 seconda5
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
        L(x);
        for (int i1 = 0; i1 < 3; i1++)
        {
            /*@a2*/y = x;
            if (In(3)) return;
            for (int i3 = 0; i3 < 3; i3++)
            {
                L(x);
                /*@a4*/x = 2;
                /*@a5*/y = y;
                for (int i6 = 0; i6 < 3; i6++)
                {
                    /*@a7*/x = x;
                }
            }
        }
        /*@a8*/y = y;
        /*@a9*/y = (In(2) ? x : y);
        if (In(0))
        {
            /*@a10*/y = y + 1;
        }
        if (In(3)) return;
        /*@a11*/y = y + 4;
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
