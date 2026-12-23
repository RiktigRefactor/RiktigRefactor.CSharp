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
static int v = 5;
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c) { T("t"); int v = 1; } else { T("f"); int v = 1; }
        /*@b*/if (c) { T("t"); const int v = 1; } else { T("f"); const int v = 1; }
        /*@d*/if (c) { T("t"); void L() { } } else { T("f"); void L() { } }
        /*@e*/if (c) { T("t"); using var d = (IDisposable?)null; } else { T("f"); using var d = (IDisposable?)null; }
        /*@f*/if (c) { T("t"); L1: T(v); } else { T("f"); L1: T(v); }
        /*@g*/if (c) { T("t"); { L2: T(v); } } else { T("f"); { L2: T(v); } }
        /*@h*/if (c) { T("t"); { goto L3; L3: T(v); } } else { T("f"); { goto L3; L3: T(v); } }
        /*@i*/if (c) { T("t"); ref int r = ref v; } else { T("f"); ref int r = ref v; }
        T(v);
    }
}
