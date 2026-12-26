// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        int n = 0;
        /*@a*/if (a) // head
        { // open
            return 1; // one
        } // close
        // mid
        else // else
        { // open2
            // f2
            n = 4; // four
        } // end
        return n; // ret
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
