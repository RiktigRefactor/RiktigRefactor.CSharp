// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        object o = 5;
        if (o is int x) { L(x); /*@a*/x = 7; L(x); }
        int.TryParse("3", out var y); L(y); /*@b*/y = 4; L(y);
        foreach (var q in new[] { 1, 2 }) { int k = q; L(k); /*@c*/k = q * 2; L(k); }
        for (int i = 0; i < 3; i++) { L(i); /*@d*/i = i + 1; L(i); }
        int s = 0; while (s < 3) { /*@e*/s = s + 1; L(s); }
        int r = 0; do { /*@f*/r = 5; L(r); } while (r < 3);
    }
}
