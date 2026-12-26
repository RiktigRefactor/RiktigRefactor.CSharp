// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int F(bool c)
    {
        // lead
        /*@a*/if (c) // after header
        { // open
            // first
            L("body"); // tail
            // last
        } // close body
        else // after else
        { // open else
            return 0; // ret
        } // close else
        return 1;
    }
    static int G(bool c)
    {
        /*@b*/if (c) /* why */ return 0; // done
        else /* otherwise */ L("else"); // tail
        return 1;
    }
    static int H(bool c)
    {
        /*@c*/if (c)
        {
            L("body"); /* trailing block */
        }
        // between
        return 1; // the end
    }
    static int I(bool c)
    {
        /*@d*/if (c)
            L("body"); // x
        else
            return 0; // y
        return 1;
    }
    static int J(bool c)
    {
        /*@e*/if (c)
        {
            return 0;
        }
        // about else
        else
        {
            /* a */ L("else"); /* b */
        } /* c */
        return 1;
    }
    static int K(bool c)
    {
        /*@f*/if (!c /* neg */) { L("one"); } else { return 0; } // same line
        return 1;
    }
    static void Main() { foreach (var c in new[] { true, false }) { L(F(c)); L(G(c)); L(H(c)); L(I(c)); L(J(c)); L(K(c)); } }
}
