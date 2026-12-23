// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Chk(bool b, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? e = null) => T(b + "|" + e + "|");
    static void Val(object? b, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? e = null) => T(b + "|" + e + "|");
    static int sf = 3;
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int a = 1, b = 2;
        /*@a*/if (c)
        {
            a++;
            Chk(a  ==  b);
        }
        else
        {
            b++;
            Chk(a == b);
        }
        /*@b*/if (c)
        {
            a++;
            Chk(a /*x*/ == b);
        }
        else
        {
            b++;
            Chk(a == b);
        }
        /*@d*/if (c)
        {
            a++;
            Chk(a == 0x10);
        }
        else
        {
            b++;
            Chk(a == 16);
        }
        /*@e*/if (c)
        {
            a++;
            Chk(@a == b);
        }
        else
        {
            b++;
            Chk(a == b);
        }
        /*@f*/if (c)
        {
            a++;
            Chk(\u0061 == b);
        }
        else
        {
            b++;
            Chk(a == b);
        }
        /*@g*/if (c)
        {
            a++;
            Chk((a) == b);
        }
        else
        {
            b++;
            Chk(a == b);
        }
        /*@h*/if (c)
        {
            a++;
            Chk(a == b );
        }
        else
        {
            b++;
            Chk( a == b);
        }
        /*@i*/if (c)
        {
            a++;
            Chk(a == 1_6);
        }
        else
        {
            b++;
            Chk(a == 16);
        }
        /*@j*/if (c)
        {
            a++;
            Val("a\tb");
        }
        else
        {
            b++;
            Val("a	b");
        }
        /*@k*/if (c)
        {
            a++;
            Val("\x41");
        }
        else
        {
            b++;
            Val("A");
        }
        /*@l*/if (c)
        {
            a++;
            Val(P.sf);
        }
        else
        {
            b++;
            Val(sf);
        }
        /*@m*/if (c)
        {
            a++;
            Val(global::P.sf);
        }
        else
        {
            b++;
            Val(P.sf);
        }
        /*@n*/if (c)
        {
            a++;
            Val(1.0);
        }
        else
        {
            b++;
            Val(1.00);
        }
        /*@o*/if (c)
        {
            a++;
            Val(1d);
        }
        else
        {
            b++;
            Val(1D);
        }
    }
}
