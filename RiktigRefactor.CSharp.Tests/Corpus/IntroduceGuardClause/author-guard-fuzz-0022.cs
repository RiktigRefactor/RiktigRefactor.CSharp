// ATTACK a1 -
// ATTACK a3 -
// ATTACK a9 -
// ATTACK a11 -
// ATTACK a13 -
// ATTACK a17 -
// ATTACK a20 -
// ATTACK a22 -
// ATTACK a25 -
// ATTACK a27 -
// ATTACK a32 -
// ATTACK a34 -
// ATTACK a36 -
// ATTACK a40 -
// ATTACK a42 -
// ATTACK a46 -
// ATTACK a48 -
// ATTACK a50 -
// ATTACK a52 -
// ATTACK a54 -
// ATTACK a56 -
// ATTACK a58 -
// ATTACK a60 -
// ATTACK a62 -
// ATTACK a66 -
// ATTACK a69 -
// ATTACK a72 -
// ATTACK a75 -
// ATTACK a77 -
// ATTACK a79 -
// ATTACK a81 -
// ATTACK a85 -
// ATTACK a87 -
// ATTACK a89 -
// ATTACK a93 -
using System;
using System.Collections.Generic;
class P
{
    static int bits, g, steps;
    static readonly List<Action> fs = [];
    static bool In(int i) => (bits & (1 << (i + g++ % 2))) != 0;
    static int G() { L("g"); return g++; }
    static void L(object o) { if (++steps > 200) throw new OperationCanceledException(); Console.Write(o + " "); }
    class D(int n) : IDisposable { public void Dispose() => Console.Write("d" + n + " "); }
    static int Run()
    {
        int x = 0;
        int y = 3;
        /*@a1*/if (In(0) && y > 2)
        {
            x = x;
            /*@a3*/if (x % 2 == 0)
            {
                try
                {
                    int z5_0 = x + 1;
                    fs.Add(() => z5_0++);
                    L(x);
                    L(6);
                }
                catch (Exception)
                {
                    L(y);
                }
            }
            else if (In(1) || x > 3)
            {
                L(x);
                int z7_2 = y;
                L(z7_2);
            }
            L(x);
            return x + y;
        }
        else if (In(2) && y > 2)
        {
            /*@a9*/if ((object)x is int p10)
            {
                y = G();
            }
            return x + y;
        }
        else
        {
            L(x);
            try
            {
                /*@a11*/if (!In(2))
                {
                    L(0);
                    L(x + 1);
                    L(y);
                }
                return x + y;
            }
            finally
            {
                /*@a13*/if (In(2) && y > 2)
                {
                    L(x + 1);
                    throw new Exception("t" + x);
                }
                else if (x < y)
                {
                    int z16_1 = x;
                    L(z16_1);
                }
                else
                {
                    L(6);
                    L(y);
                    y = y * 2;
                }
            }
        }
        switch (x % 2)
        {
            case 0:
                /*@a17*/if (In(2) || x > 3)
                {
                    x = G();
                    L(x);
                }
                else if (In(0) || x > 3)
                {
                    /*@a20*/if (In(3) && y > 2)
                    {
                        L(5);
                        L(x + 1);
                    }
                    else
                    {
                        L(x);
                        y = x;
                        L(x + 1);
                        throw new Exception("t" + x);
                    }
                    /*@a22*/if ((object)x is int p23)
                    {
                        y = x;
                        return x;
                    }
                    int z24_3 = 6;
                    L(z24_3);
                    return x + y;
                }
                else
                {
                    L(x);
                    throw new Exception("t" + x);
                }
                /*@a25*/if (x % 2 == 0)
                {
                    /*@a27*/if (In(1) && y > 2)
                    {
                        int z29_0 = x + 1;
                        L(z29_0);
                        using var d30 = new D(x);
                        L(x + 1);
                    }
                    else
                    {
                        L(G());
                        return G();
                    }
                    return x;
                }
                else
                {
                    try
                    {
                        x = x;
                    }
                    finally
                    {
                        using var d31 = new D(x);
                    }
                    /*@a32*/if (In(2))
                    {
                        L(y);
                    }
                    break;
                    throw new Exception("t" + x);
                }
                /*@a34*/if (In(1) && y > 2)
                {
                    /*@a36*/if ((object)x is int p37)
                        L(y * 2);
                    break;
                }
                else
                {
                    x = y;
                    try
                    {
                        int z38_0 = x;
                        fs.Add(() => z38_0++);
                    }
                    catch (Exception)
                    {
                        int z39_3 = y * 2;
                        fs.Add(() => z39_3++);
                        L(y * 2);
                    }
                }
                break;
            default:
                x = y * 2;
                /*@a40*/if ((object)x is int p41)
                {
                    /*@a42*/if ((object)x is int p43)
                    {
                        int z44_0 = x;
                        fs.Add(() => z44_0++);
                        L(x);
                    }
                    else
                    {
                        x = y;
                        L(x);
                    }
                }
                else if (x < y)
                {
                    /*@a46*/if (In(2) && y > 2)
                    {
                        L(x + 1);
                        L(y * 2);
                        L(y * 2);
                    }
                    else
                    {
                        y = 5;
                        x = y;
                        L(y * 2);
                    }
                }
                else
                {
                    /*@a48*/if (In(1))
                    {
                        L(x);
                        x = y * 2;
                        return x + y;
                    }
                    else
                    {
                        L(y);
                        L(0);
                        L(x + 1);
                        return G();
                    }
                    /*@a50*/if (x % 2 == 0)
                    {
                        L(x);
                        L(y);
                    }
                    return x + y;
                    throw new Exception("t" + x);
                }
                break;
        }
        /*@a52*/if (x % 2 == 0)
        {
            /*@a54*/if (x % 2 == 0)
            {
                /*@a56*/if (x < y)
                {
                    x = y * 2;
                    L(5);
                    return x + y;
                }
                /*@a58*/if ((object)x is int p59)
                {
                    L(2);
                    L(x);
                    L(x);
                }
            }
            else
            {
                switch (x % 2)
                {
                    case 0:
                        L(y);
                        L(6);
                        L(x);
                        break;
                    default:
                        L(y);
                        break;
                }
                /*@a60*/if (!In(3))
                    L(y * 2);
                else
                {
                    x = x + 1;
                    L(0);
                }
                return x;
            }
            /*@a62*/if (In(1) && y > 2)
            {
                L(x);
            }
            else
            {
                x = x;
                using var d64 = new D(x);
                return G();
            }
            try
            {
                for (int i65 = 0; i65 < 3; i65++)
                {
                    L(x + 1);
                }
                /*@a66*/if ((object)x is int p67)
                {
                    int z68_0 = x;
                    L(z68_0);
                    L(x);
                    L(y);
                }
                else
                {
                    L(x + 1);
                    L(y * 2);
                }
                y = y;
            }
            catch (Exception)
            {
                /*@a69*/if ((object)x is int p70)
                {
                    L(x + 1);
                    L(y * 2);
                    L(x);
                    throw new Exception("t" + x);
                }
                else if (In(1) && y > 2)
                {
                    y = x + 1;
                    L(x);
                    return x + y;
                }
                else
                {
                    L(G());
                    return x;
                }
                try
                {
                    L(G());
                    L(x);
                    L(x + 1);
                }
                catch (Exception)
                {
                    L(x + 1);
                    L(y);
                }
                /*@a72*/if (x < y)
                {
                    L(7);
                    L(y * 2);
                    L(y);
                }
                return x;
            }
        }
        else
        {
            try
            {
                y = x + 1;
                for (int i74 = 0; i74 < 3; i74++)
                {
                    L(4);
                    L(G());
                    L(x + 1);
                }
            }
            finally
            {
                x = 2;
            }
            return G();
        }
        /*@a75*/if (x < y)
        {
            /*@a77*/if (In(2) || x > 3)
            {
                /*@a79*/if (!In(3))
                {
                    L(x + 1);
                }
                else
                {
                    L(x);
                }
                /*@a81*/if (x < y)
                {
                    L(8);
                    L(x);
                }
                else
                {
                    y = G();
                }
            }
            else if (!In(2))
            {
                for (int i84 = 0; i84 < 3; i84++)
                {
                    L(y);
                    L(y * 2);
                }
                /*@a85*/if (!In(0))
                {
                    L(3);
                    L(x);
                    L(G());
                }
                else
                {
                    L(y);
                    L(x + 1);
                    L(x + 1);
                }
                throw new Exception("t" + x);
            }
            else
            {
                try
                {
                    x = y * 2;
                }
                catch (Exception)
                {
                    L(x + 1);
                }
                /*@a87*/if ((object)x is int p88)
                {
                    x = y * 2;
                    L(y);
                    throw new Exception("t" + x);
                }
                return G();
            }
            /*@a89*/if (In(3) && y > 2)
            {
                switch (x % 2)
                {
                    case 0:
                        int z91_0 = y * 2;
                        fs.Add(() => z91_0++);
                        y = x + 1;
                        break;
                    default:
                        int z92_3 = y * 2;
                        fs.Add(() => z92_3++);
                        L(7);
                        break;
                }
                /*@a93*/if ((object)x is int p94)
                {
                    L(G());
                    L(3);
                }
                else if (In(2) || x > 3)
                {
                    int z96_1 = y;
                    L(z96_1);
                    L(y * 2);
                    x = y;
                }
                else
                {
                    L(8);
                    L(y);
                    y = y * 2;
                }
                L(x);
            }
            return x + y;
        }
        return x + y;
        return x * 10 + y;
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0; fs.Clear();
            try { Console.Write("r" + Run()); foreach (var f in fs) f(); } catch (Exception e) { Console.Write(e.GetType().Name + e.Message); }
            Console.WriteLine();
        }
    }
}
