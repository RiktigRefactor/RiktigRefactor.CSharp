// ATTACK a2 seconda2
// ATTACK a3 seconda3
// ATTACK a4 seconda4
// ATTACK a5 seconda5
// ATTACK a6 seconda6
// ATTACK a7 seconda7
// ATTACK a8 seconda8
// ATTACK a9 seconda9
// ATTACK a10 seconda10
// ATTACK a13 seconda13
// ATTACK a14 seconda14
// ATTACK a15 seconda15
// ATTACK a16 seconda16
// ATTACK a17 seconda17
// ATTACK a18 seconda18
// ATTACK a19 seconda19
// ATTACK a20 seconda20
// ATTACK a22 seconda22
// ATTACK a23 seconda23
// ATTACK a25 seconda25
// ATTACK a26 seconda26
// ATTACK a28 seconda28
// ATTACK a29 seconda29
// ATTACK a30 seconda30
// ATTACK a31 seconda31
// ATTACK a32 seconda32
// ATTACK a33 seconda33
// ATTACK a34 seconda34
// ATTACK a35 seconda35
// ATTACK a36 seconda36
// ATTACK a37 seconda37
// ATTACK a38 seconda38
// ATTACK a39 seconda39
// ATTACK a40 seconda40
// ATTACK a41 seconda41
// ATTACK a42 seconda42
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
        x += (In(2) ? y : y);
        L(y);
        for (int i1 = 0; i1 < 3; i1++)
        {
            /*@a2*/x = x;
            L(x);
            /*@a3*/x = x;
            /*@a4*/x = 8;
        }
        try
        {
            /*@a5*/y = 5;
            if (In(3))
            {
                /*@a6*/y = 7;
                /*@a7*/y = 0;
            }
            if (In(1))
            {
                L(y);
                L(x);
                /*@a8*/x = y;
            }
        }
        finally
        {
            if (In(0))
            {
                /*@a9*/x = y;
                /*@a10*/y = 5;
                lab11:
                L(y);
                L(x);
                y += x;
                if (G() < 30 && In(0)) goto lab11;
            }
            for (int i12 = 0; i12 < 3; i12++)
            {
                if (In(1))
                {
                    L(x);
                    L(y);
                }
                else
                {
                    /*@a13*/y = 5;
                    L(y);
                    L(x);
                }
                /*@a14*/x = y;
                /*@a15*/y = x;
                /*@a16*/x = y;
            }
            /*@a17*/y = y;
            /*@a18*/y = 4;
        }
        L(y);
        if (In(0))
        {
            if (In(2))
            {
                /*@a19*/x = x;
                /*@a20*/y = 1;
                for (int i21 = 0; i21 < 3; i21++)
                {
                    L(y);
                    /*@a22*/y = y + 3;
                }
            }
            else
            {
                /*@a23*/y = 6;
                for (int i24 = 0; i24 < 3; i24++)
                {
                    if (In(1)) return;
                }
                try
                {
                    /*@a25*/y = x;
                    L(y);
                    if (In(0)) return;
                }
                finally
                {
                    L(y);
                    L(y);
                    /*@a26*/y = 6;
                }
            }
            x += (In(3) ? y : x);
            lab27:
            L(x);
            try
            {
                /*@a28*/x = y;
                /*@a29*/x = x;
            }
            finally
            {
                L(y);
                L(y);
                /*@a30*/y = x;
            }
            /*@a31*/y = y;
            try
            {
                x += y;
            }
            finally
            {
                /*@a32*/y = 8;
                /*@a33*/x = x;
                x += x;
            }
            if (G() < 30 && In(0)) goto lab27;
            if (In(2)) throw new Exception();
        }
        else
        {
            /*@a34*/x = y;
            /*@a35*/x = (In(1) ? x : y);
            if (In(3))
            {
                /*@a36*/x = x + 2;
                try
                {
                    /*@a37*/y = x + 3;
                    L(y);
                }
                catch (Exception)
                {
                    /*@a38*/y = (In(1) ? x : x);
                    L(x);
                    /*@a39*/x = 8;
                }
                L(y);
                L(y);
            }
            else
            {
                L(y);
                /*@a40*/y = 4;
                L(y);
                L(y);
            }
            /*@a41*/x = y + 1;
        }
        /*@a42*/x = 8;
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
