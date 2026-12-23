// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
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
            Chk(a ==
                b);
        }
        /*@a2*/if (c)
        {
            a++;
            Chk(a ==
                b);
        }
        else
        {
            b++;
            Chk(a ==
                b);
        }
            /*@b*/if (c)
            {
                a++;
                Chk(a ==
                    b);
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
                a == b
            );
        }
        else
        {
            b++;
            Chk(
                a == b
            );
        }
        /*@e*/if (c)
        {
            a++;
            Chk(a ==
b);
        }
        else
        {
            b++;
            Chk(a ==
b);
        }
        {
        /*@f*/if (c)
        {
            a++;
            Chk(a ==
            b);
        }
        else
        {
            b++;
            Chk(a ==
            b);
        }
        }
    }
}
