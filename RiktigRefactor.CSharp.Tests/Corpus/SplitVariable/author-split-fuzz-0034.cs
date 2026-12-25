// ATTACK a1 seconda1
// ATTACK a2 seconda2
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
// ATTACK a30 seconda30
// ATTACK a32 seconda32
// ATTACK a33 seconda33
// ATTACK a34 seconda34
// ATTACK a35 seconda35
// ATTACK a36 seconda36
// ATTACK a37 seconda37
// ATTACK a38 seconda38
// ATTACK a39 seconda39
// ATTACK a40 seconda40
// ATTACK a42 seconda42
// ATTACK a43 seconda43
// ATTACK a44 seconda44
// ATTACK a45 seconda45
// ATTACK a46 seconda46
// ATTACK a47 seconda47
// ATTACK a48 seconda48
// ATTACK a49 seconda49
// ATTACK a50 seconda50
// ATTACK a51 seconda51
// ATTACK a52 seconda52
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
        /*@a1*/x = y;
        x += x;
        L(x);
        try
        {
            y += 1;
            L(x);
            L(y);
            switch (N(2))
            {
                case 0:
                    L(x);
                    break;
                case 1:
                    /*@a2*/x = x;
                    switch (N(1))
                    {
                        case 0:
                            /*@a3*/x = y;
                            break;
                        case 1:
                            L(y);
                            if (In(3)) return;
                            /*@a4*/x = (In(0) ? x : y);
                            break;
                        default:
                            L(y);
                            /*@a5*/y = 1;
                            /*@a6*/y = x;
                            /*@a7*/y = 7;
                            break;
                    }
                    if (In(3)) throw new Exception();
                    if (In(2))
                    {
                        /*@a8*/x = 3;
                        L(y);
                        L(x);
                        L(y);
                    }
                    break;
                default:
                    /*@a9*/y = y;
                    L(x);
                    if (G() > 40) break; goto case 1;
            }
        }
        catch (Exception)
        {
            L(x);
            for (int i10 = 0; i10 < 3; i10++)
            {
                if (In(0)) return;
                switch (N(2))
                {
                    case 0:
                        /*@a11*/y = 0;
                        break;
                    case 1:
                        /*@a12*/y = (In(0) ? x : x);
                        break;
                    default:
                        x += y;
                        /*@a13*/x = 0;
                        /*@a14*/x = y;
                        /*@a15*/y = (In(0) ? x : x);
                        break;
                }
            }
        }
        try
        {
            /*@a16*/y = 2;
            /*@a17*/x = 5;
            /*@a18*/x = 4;
            for (int i19 = 0; i19 < 3; i19++)
            {
                /*@a20*/y = y + 2;
                try
                {
                    if (In(1)) throw new Exception();
                    L(x);
                    /*@a21*/x = 2;
                    /*@a22*/y = (In(0) ? x : y);
                }
                finally
                {
                    /*@a23*/x = x;
                    L(y);
                }
            }
        }
        finally
        {
            /*@a24*/x = 5;
            if (In(1))
            {
                try
                {
                    L(x);
                    /*@a25*/y = 5;
                    L(x);
                }
                catch (Exception) when (W(y))
                {
                    /*@a26*/x = x + 3;
                    /*@a27*/x = (In(2) ? x : y);
                    L(x);
                }
                finally
                {
                    /*@a28*/y = x;
                    /*@a29*/y = x;
                }
            }
            else
            {
                if (In(2))
                {
                    L(y);
                    /*@a30*/x = 3;
                    L(y);
                }
            }
            try
            {
                lab31:
                L(y);
                y += 5;
                L(y);
                L(y);
                if (G() < 30 && In(1)) goto lab31;
                if (In(1))
                {
                    L(x);
                    /*@a32*/y = x;
                }
                /*@a33*/y = y + 2;
                /*@a34*/x = 8;
            }
            finally
            {
                /*@a35*/y = (In(2) ? x : x);
                if (In(3))
                {
                    /*@a36*/x = 8;
                    L(x);
                    if (In(3)) throw new Exception();
                    /*@a37*/y = y;
                }
                else
                {
                    /*@a38*/x = (In(2) ? y : y);
                }
            }
        }
        if (In(1))
        {
            /*@a39*/x = y;
            x += (In(2) ? x : x);
            /*@a40*/y = 8;
            for (int i41 = 0; i41 < 3; i41++)
            {
                /*@a42*/x = 2;
                /*@a43*/x = x;
                /*@a44*/y = y;
            }
        }
        else
        {
            if (In(3))
            {
                try
                {
                    L(x);
                    if (In(3)) throw new Exception();
                    L(x);
                }
                catch (Exception) when (W(y))
                {
                    if (In(0)) throw new Exception();
                    /*@a45*/x = 2;
                }
                /*@a46*/y = 1;
                /*@a47*/x = y + 3;
                /*@a48*/y = (In(3) ? y : x);
            }
            /*@a49*/y = x + 4;
            /*@a50*/x = 5;
            /*@a51*/y = y;
        }
        /*@a52*/x = y;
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
