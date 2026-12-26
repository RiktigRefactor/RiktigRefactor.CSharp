// ATTACK a second
// ATTACK b second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        int x = 1; L(x);
        /*@a*/x = 2;
        var t = (x, 3); L(t.x);
        var a = new { x, y = 1 }; L(a);
        (int p, int q) r = (x, 4); L(r.p);
        L(new { z = (x, 1).x });
        object o = (x, 1); L(o);
        L($"{x}");
        var arr = new[] { (x, 1) }; L(arr[0].x);
        /*@b*/x = 3; L(x);
    }
}
