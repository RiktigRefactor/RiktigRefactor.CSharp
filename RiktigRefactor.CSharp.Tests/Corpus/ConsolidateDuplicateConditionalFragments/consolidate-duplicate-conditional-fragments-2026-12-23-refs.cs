// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static volatile int vol;
    static int side;
    static int PropSide { get { T("prop"); return ++side; } }
    static void Swap(ref int x, ref int y) { (x, y) = (y, x); }
    static void Out(out int x, int v) { x = v; }
    struct S { public int V; public void Inc() => V++; }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int a = 1, b = 10;
        ref int r = ref a;
        /*@a*/if (c)
        {
            r = ref b;
            r++;
        }
        else
        {
            r = ref a;
            r++;
        }
        T(a + " " + b);
        /*@b*/if (c)
        {
            r += 5;
            r = ref a;
        }
        else
        {
            r += 7;
            r = ref a;
        }
        T(a + " " + b);
        Span<int> sp = stackalloc int[2];
        /*@d*/if (c)
        {
            sp[0] = 4;
            sp = sp.Slice(1);
        }
        else
        {
            sp[1] = 5;
            sp = sp.Slice(1);
        }
        T(sp.Length + " " + sp[0]);
        /*@e*/if (c)
        {
            a = 3;
            Swap(ref a, ref b);
        }
        else
        {
            b = 4;
            Swap(ref a, ref b);
        }
        T(a + " " + b);
        /*@f*/if (c)
        {
            a = 3;
            Out(out a, a + PropSide);
        }
        else
        {
            b = 4;
            Out(out a, a + PropSide);
        }
        T(a + " " + b + " " + side);
        /*@g*/if (c)
        {
            vol = 3;
            vol += PropSide;
        }
        else
        {
            vol = 4;
            vol += PropSide;
        }
        T(vol);
        ref readonly int rr = ref (c ? ref a : ref b);
        /*@h*/if (c)
        {
            a++;
            T(rr);
        }
        else
        {
            b++;
            T(rr);
        }
        S s = default;
        /*@i*/if (c)
        {
            s.V = 2;
            s.Inc();
        }
        else
        {
            s.V = 5;
            s.Inc();
        }
        T(s.V);
    }
}
