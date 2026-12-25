// ATTACK a1 seconda1
// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a9 seconda9
// ATTACK a11 seconda11
// ATTACK a12 seconda12
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a17 seconda17
// ATTACK a18 seconda18
// ATTACK a20 seconda20
// ATTACK a22 seconda22
// ATTACK a23 seconda23
// ATTACK a24 seconda24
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
        /*@a1*/x = x;
        /*@a2*/x = y;
        switch (N(2))
        {
            case 0:
                /*@a3*/y = y;
                /*@a4*/y = 1;
                if (G() > 40) break; goto case 1;
            case 1:
                L(x);
                switch (N(2))
                {
                    case 0:
                        L(y);
                        try
                        {
                            L(y);
                        }
                        catch (Exception) when (W(x))
                        {
                            /*@a5*/y = y + 1;
                            L(y);
                        }
                        /*@a6*/x = x;
                        L(y);
                        if (G() > 40) break; goto case 1;
                    case 1:
                        if (In(0))
                        {
                            x += x;
                            L(y);
                            L(x);
                            L(y);
                        }
                        else
                        {
                            L(x);
                            L(x);
                        }
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            L(y);
                        }
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            L(y);
                            if (In(0)) throw new Exception();
                            /*@a9*/x = 4;
                            L(y);
                        }
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            L(y);
                            if (In(3)) throw new Exception();
                            L(x);
                        }
                        break;
                    default:
                        try
                        {
                            if (In(0)) throw new Exception();
                            if (In(1)) return;
                            /*@a11*/x = x;
                        }
                        finally
                        {
                            L(x);
                            L(y);
                        }
                        break;
                }
                break;
            default:
                if (In(1))
                {
                    /*@a12*/x = x + 4;
                }
                if (G() > 40) break; goto case 1;
        }
        /*@a13*/x = x;
        try
        {
            /*@a14*/x = x;
            for (int i15 = 0; i15 < 3; i15++)
            {
                for (int i16 = 0; i16 < 3; i16++)
                {
                    L(x);
                }
                /*@a17*/y = x + 2;
            }
            if (In(0)) throw new Exception();
        }
        finally
        {
            L(y);
            /*@a18*/x = 5;
            for (int i19 = 0; i19 < 3; i19++)
            {
                if (In(3)) break;
                L(x);
                if (In(0)) break;
            }
            try
            {
                /*@a20*/y = 0;
            }
            catch (Exception)
            {
                lab21:
                L(y);
                /*@a22*/x = x;
                L(x);
                if (G() < 30 && In(0)) goto lab21;
                /*@a23*/y = x + 4;
                if (In(3)) throw new Exception();
            }
        }
        /*@a24*/x = 5;
        x += 7;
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
