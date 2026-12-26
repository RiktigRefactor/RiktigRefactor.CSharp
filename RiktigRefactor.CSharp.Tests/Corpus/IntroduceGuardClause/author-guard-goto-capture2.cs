// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        var fs = new List<Func<int>>();
        int i = 0;
        again:
        if (i > 5) return fs.Sum(q => q());
        /*@a*/if (i >= 0)
        {
            int w = i;
            fs.Add(() => w++ + w);
            i++;
            if (i < 4) goto again;
        }
        return fs.Sum(q => q()) + i;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
