// ATTACK a2 -
// ATTACK a4 -
// ATTACK a6 -
// ATTACK a8 -
// ATTACK a11 -
// ATTACK a14 -
// ATTACK a16 -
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
        y = x;
        int z1_2 = y;
        L(z1_2);
        /*@a2*/if (!In(3))
        {
            y = x + 1;
            x = y * 2;
            y = y;
        }
        else
        {
            x = 2;
        }
        /*@a4*/if ((object)x is int p5)
        {
            /*@a6*/if (x % 2 == 0)
            {
                /*@a8*/if (!In(1))
                {
                    int z10_2 = x;
                    fs.Add(() => z10_2++);
                    y = G();
                    y = y;
                }
                else
                {
                    L(6);
                    throw new Exception("t" + x);
                }
                /*@a11*/if (x % 2 == 0)
                    L(2);
                return x + y;
            }
            else
            {
                lab13:
                L(x);
                L(x + 1);
                if (G() < 9) goto lab13;
            }
            /*@a14*/if (!In(0))
            {
                /*@a16*/if (In(3))
                {
                    L(x);
                    int z18_3 = 6;
                    fs.Add(() => z18_3++);
                    int z19_3 = G();
                    fs.Add(() => z19_3++);
                }
                throw new Exception("t" + x);
            }
            throw new Exception("t" + x);
        }
        x = G();
        L(y);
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
