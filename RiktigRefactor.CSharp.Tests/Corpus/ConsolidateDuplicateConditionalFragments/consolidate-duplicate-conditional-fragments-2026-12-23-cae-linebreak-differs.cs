// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Chk(bool b, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? e = null) => T(b + "|" + e + "|");
    static void Val(object? b, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? e = null) => T(b + "|" + e + "|");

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
            Chk(a ==
                b);
        }
        else
        {
            b++;
            Chk(a == b);
        }
        /*@b*/if (c)
        {
            a++;
            Chk(a == b);
        }
        else
        {
            b++;
            Chk(a ==
                b);
        }
        /*@d*/if (c)
        {
            a++;
            Chk(
                a == b);
        }
        else
        {
            b++;
            Chk(a == b);
        }
        /*@e*/if (c)
        {
            a++;
            Val($"{a
                }");
        }
        else
        {
            b++;
            Val($"{a}");
        }
        /*@f*/if (c)
        {
            a++;
            Val(a	+ b);
        }
        else
        {
            b++;
            Val(a + b);
        }
        /*@g*/if (c)
        {
            a++;
            Val((a, b));
        }
        else
        {
            b++;
            Val((a,b));
        }
        /*@h*/if (c)
        {
            a++;
            Val(a, "x");
            Val(a + b, null);
        }
        else
        {
            b++;
            Val(a, "x");
            Val(a  +  b, null);
        }
    }
}
