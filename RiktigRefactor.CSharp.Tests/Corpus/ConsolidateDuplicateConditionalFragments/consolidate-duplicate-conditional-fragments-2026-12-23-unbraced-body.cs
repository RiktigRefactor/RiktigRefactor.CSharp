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

    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int x = 0;
        for (int i = 0; i < 3; i++)
            /*@a*/if (c == (i == 1)) { x++; T(x); } else { x += 2; T(x); }
        while (x < 20)
            /*@b*/if (c) { x += 5; T(x); } else { x += 7; T(x); }
        if (x > 0)
            /*@d*/if (c) { x += 5; T(x); } else { x += 7; T(x); }
        else
            /*@e*/if (c) { x += 5; T(x); } else { x += 7; T(x); }
        lock (typeof(P))
            /*@f*/if (c) { x += 5; T(x); } else { x += 7; T(x); }
        using (null)
            /*@g*/if (c) { x += 5; T(x); } else { x += 7; T(x); }
        foreach (var q in new[] { 1, 2 })
            /*@h*/if (c) { x += q; T(x); } else { x -= q; T(x); }
        do
            /*@i*/if (c) { x += 5; T(x); } else { x += 7; T(x); }
        while (x < 60);
        T("end");
    }
}
