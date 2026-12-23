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

    static int Two(int x, int y) => x + y;
    static int Three(bool b, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? e = null) { T(e + "|"); return 1; }
    static void Par(int k, bool b, bool d, [System.Runtime.CompilerServices.CallerArgumentExpression("d")] string? e = null, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? e2 = null) { T(e + "|" + e2 + "|"); }

    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int a = 1, b = 2;
        /*@a*/if (c)
        {
            T("t");
            for (int i = 0; i < 1; i++)
            {
                Chk(a ==
                    b);
            }
        }
        else
        {
            T("f");
            for (int i = 0; i < 1; i++)
            {
                Chk(a ==
                    b);
            }
        }
        /*@b*/if (c)
        {
            T("t");
            Chk(a == b,
                "x");
            Chk(e: "y",
                b: a == b);
        }
        else
        {
            T("f");
            Chk(a == b,
                "x");
            Chk(e: "y",
                b: a == b);
        }
        /*@d*/if (c)
        {
            T("t");
            Chk(a == b && Two(a,
                b) > 0);
        }
        else
        {
            T("f");
            Chk(a == b && Two(a,
                b) > 0);
        }
        /*@e*/if (c)
        {
            T("t");
            Two(a, Three(b ==
                a));
        }
        else
        {
            T("f");
            Two(a, Three(b ==
                a));
        }
        /*@f*/if (c)
        {
            T("t");
            Par(1, a ==
                b, a !=
                b);
        }
        else
        {
            T("f");
            Par(1, a ==
                b, a !=
                b);
        }
        /*@g*/if (c)
        {
            T("t");
            Chk(a == b
            /* c */ );
        }
        else
        {
            T("f");
            Chk(a == b
            /* c */ );
        }
        /*@h*/if (c)
        {
            T("t");
            Chk(a /* c
                 d */ == b);
        }
        else
        {
            T("f");
            Chk(a /* c
                 d */ == b);
        }
    }
}
