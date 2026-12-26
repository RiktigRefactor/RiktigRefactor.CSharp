// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
class P
{
    static bool T(out int v) { v = 7; return true; }
    static int F(int a)
    {
        int r = 0;
        if (a == 0) r = 1;
        else /*@a*/if (false) r = 2;
        else if (a == 1) r = 3;
        else /*@b*/if (true) { int q = a; r = q; }
        else r = 5;
        if (a == 0) r += 10;
        else /*@c*/if (true) T(out r);
        else if (T(out var z)) r += z;
        L: /*@d*/if (true) { int w = r; r = w + 1; }
        if (r < 3) goto L;
        do /*@e*/if (false) r++; while (r < 0);
        if (a == 2)
            /*@f*/if (1 != 1) r = 99;
        return r;
    }
    static void Main() { for (int i = 0; i < 4; i++) Console.WriteLine(F(i)); }
}
