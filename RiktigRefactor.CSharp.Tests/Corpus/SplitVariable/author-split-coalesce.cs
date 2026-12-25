// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK z second
// ATTACK d second
// ATTACK e second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        string s = null; string t = null; bool c = Environment.TickCount64 > 0;
        /*@a*/s = c ? "a" : null; L(s ?? t ?? "n");
        /*@b*/t = s ?? (c ? "b" : "c"); L(t);
        /*@c*/s = c switch { true => t, false => s }; L(s);
        int x = 1; int y = /*@z*/x = 3; L(x + y);
        /*@d*/x = y = 4; L(x + y); /*@e*/y = x; L(y); L(x = 9); L(x);
    }
}
