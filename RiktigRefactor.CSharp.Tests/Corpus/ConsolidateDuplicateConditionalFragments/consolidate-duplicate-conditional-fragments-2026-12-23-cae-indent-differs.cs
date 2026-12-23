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
        /*@b*/if (c)
        {
            a++;
            Chk(a /* c
                 d */ == b);
        }
        else
        {
                b++;
                Chk(a /* c
                     d */ == b);
        }
        /*@d*/if (c)
        {
            a++;
            Chk(a /* c
   d */ == b);
        }
        else
        {
            b++;
            Chk(a /* c
 d */ == b);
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
        /*@f*/if (c)
        {
            a++;
            Val(@"x
  y" +
 a);
        }
        else
        {
            b++;
            Val(@"x
  y" +
a);
        }
        /*@g*/if (c)
        {
            a++;
            Val("""
                p
                """);
        }
        else
        {
                b++;
                Val("""
                    p
                    """);
        }
        /*@h*/if (c)
        {
            a++;
            Val("""
                p
                """);
        }
        else
        {
            b++;
            Val("""
                p
                """);
        }
        /*@i*/if (c)
        {
            a++;
            Val(@"x
y");
        }
        else
        {
            b++;
            Val(@"x
y");
        }
        /*@j*/if (c)
        {
            a++;
            Val($@"x{a
               }y");
        }
        else
        {
            b++;
            Val($@"x{a
               }y");
        }
        /*@k*/if (c)
        {
            a++;
            Chk(a == b // c
               );
        }
        else
        {
            b++;
            Chk(a == b // c
               );
        }
        /*@l*/if (c)
        {
            a++;
            Chk(a // c
                == b);
        }
        else
        {
            b++;
            Chk(a // c
                == b);
        }
    }
}
