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
// ATTACK a22 seconda22
// ATTACK a23 seconda23
// ATTACK a24 seconda24
// ATTACK a25 seconda25
// ATTACK a26 seconda26
// ATTACK a27 seconda27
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
using System;
class P
{
    static int bits, g, steps;
    static bool In(int i) => (bits & (1 << (i + g++ % 2))) != 0;
    [System.Diagnostics.Conditional("NEVER")] static void T(int v) => L("T" + v);
    static void H(bool on, [System.Runtime.CompilerServices.InterpolatedStringHandlerArgument("on")] Handler h) => L("H" + h.S);
    [System.Runtime.CompilerServices.InterpolatedStringHandler]
    public struct Handler { public string S; public Handler(int a, int b, bool on, out bool ok) { S = ""; ok = on; } public void AppendLiteral(string s) => S += s; public void AppendFormatted<Q>(Q q) => S += q; }
    static int N(int i) => (bits >> i) % 3;
    static int G() => g++;
    static bool W(int v) { L("w" + v); return v % 2 == 0; }
    static void L(object o) { if (++steps > 300) throw new OperationCanceledException(); Console.Write(o + " "); }
    static void Run()
    {
        int x = 0;
        int y = 1;
        /*@a1*/y = x;
        /*@a2*/x = (In(2) ? y : x);
        switch (N(3))
        {
            case 0:
                switch (N(3))
                {
                    case 0:
                        /*@a3*/y = 6;
                        /*@a4*/y = 8;
                        if (In(3)) throw new Exception();
                        if (G() > 40) break; goto case 1;
                    case 1:
                        if (In(0)) return;
                        if (In(0))
                        {
                            L($"{x = y} {y}");
                            x += x;
                            L(x);
                            if (In(1)) return;
                        }
                        break;
                    default:
                        L(y);
                        switch (N(2))
                        {
                            case 0:
                                /*@a5*/x = y;
                                /*@a6*/x = y;
                                if (G() > 40) break; goto case 1;
                            case 1:
                                /*@a7*/y = x;
                                L(x);
                                break;
                            default:
                                L(y);
                                break;
                        }
                        /*@a8*/x = y + 1;
                        L(y);
                        break;
                }
                /*@a9*/x = (In(1) ? x : y);
                /*@a10*/x = (In(0) ? y : y);
                break;
            case 1:
                for (int i11 = 0; i11 < 3; i11++)
                {
                    /*@a12*/x = 4;
                    /*@a13*/y = y;
                    /*@a14*/x = (In(3) ? x : y);
                }
                /*@a15*/y = (In(3) ? x : y);
                break;
            default:
                L(x);
                L(y);
                break;
        }
        switch (N(2))
        {
            case 0:
                /*@a16*/y = 8;
                if (In(1)) return;
                L(y);
                try
                {
                    L(y);
                    if (In(2)) throw new Exception();
                }
                finally
                {
                    if (In(0))
                    {
                        L(y);
                        L(x);
                        L(x);
                        L(x);
                    }
                    /*@a17*/y = 7;
                    L(x);
                    /*@a18*/x = y + 3;
                }
                if (G() > 40) break; goto case 1;
            case 1:
                /*@a19*/x = y;
                break;
            default:
                if (In(0))
                {
                    /*@a20*/x = x;
                    /*@a21*/y = 8;
                    /*@a22*/y = 6;
                    /*@a23*/x = (In(3) ? y : y);
                }
                else
                {
                    L(x);
                }
                break;
        }
        /*@a24*/x = x + 4;
        switch (N(3))
        {
            case 0:
                /*@a25*/x = x + 2;
                break;
            case 1:
                /*@a26*/y = y;
                break;
            default:
                switch (N(2))
                {
                    case 0:
                        /*@a27*/x = y;
                        lab28:
                        L(x);
                        L(y);
                        /*@a29*/x = 1;
                        if (G() < 30 && In(3)) goto lab28;
                        /*@a30*/x = 8;
                        break;
                    case 1:
                        /*@a31*/x = x + 2;
                        /*@a32*/x = x;
                        L(x);
                        break;
                    default:
                        /*@a33*/y = 6;
                        /*@a34*/x = 0;
                        if (G() > 40) break; goto case 1;
                }
                L(x);
                if (In(2))
                {
                    /*@a35*/x = 0;
                }
                else
                {
                    /*@a36*/y = 4;
                    switch (N(3))
                    {
                        case 0:
                            /*@a37*/y = 7;
                            L(x);
                            if (G() > 40) break; goto case 1;
                        case 1:
                            L(y);
                            if (G() > 40) break; goto case 0;
                        default:
                            L(y);
                            break;
                    }
                    /*@a38*/y = (In(2) ? y : x);
                }
                L(y);
                break;
        }
        if (In(1)) throw new Exception();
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
