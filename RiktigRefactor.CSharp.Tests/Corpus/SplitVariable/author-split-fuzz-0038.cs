// ATTACK a1 seconda1
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a11 seconda11
// ATTACK a12 seconda12
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a15 seconda15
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
        /*@a1*/y = x;
        for (int i2 = 0; i2 < 3; i2++)
        {
            L(y);
        }
        L(x);
        for (int i3 = 0; i3 < 3; i3++)
        {
            L(x);
            /*@a4*/y = x + 2;
            /*@a5*/y = x + 3;
        }
        if (In(2)) return;
        /*@a6*/y = 1;
        for (int i7 = 0; i7 < 3; i7++)
        {
            /*@a8*/y = x + 3;
            L(x);
            L(x);
            try
            {
                try
                {
                    /*@a9*/x = 8;
                }
                catch (Exception)
                {
                    if (In(3)) throw new Exception();
                    L(x);
                    /*@a10*/y = x;
                }
                finally
                {
                    /*@a11*/y = y + 3;
                    L(y);
                    L(y);
                }
            }
            catch (Exception)
            {
                L(y);
                /*@a12*/y = 8;
                if (In(1))
                {
                    L(y);
                    L(y);
                    /*@a13*/x = y;
                    /*@a14*/x = y;
                }
                else
                {
                    L(y);
                    /*@a15*/x = x;
                    if (In(2)) throw new Exception();
                }
            }
            finally
            {
                if (In(0)) throw new Exception();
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
