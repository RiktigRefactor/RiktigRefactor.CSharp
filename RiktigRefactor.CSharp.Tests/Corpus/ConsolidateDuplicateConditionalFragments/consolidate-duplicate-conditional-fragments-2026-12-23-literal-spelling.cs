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

    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int x = 0;
        /*@a*/if (c)
        {
            x++;
            T(1.0m);
        }
        else
        {
            x--;
            T(1.00m);
        }
        /*@b*/if (c)
        {
            x++;
            T(0.0);
        }
        else
        {
            x--;
            T(-0.0);
        }
        /*@d*/if (c)
        {
            x++;
            T(1 + x);
        }
        else
        {
            x--;
            T(1L + x);
        }
        /*@e*/if (c)
        {
            x++;
            T(0x10);
        }
        else
        {
            x--;
            T(16);
        }
        /*@f*/if (c)
        {
            x++;
            T("a\u0041");
        }
        else
        {
            x--;
            T("aA");
        }
        /*@g*/if (c)
        {
            x++;
            T(@"a
  b");
        }
        else
        {
            x--;
            T(@"a
    b");
        }
        /*@h*/if (c)
        {
            x++;
            T(1e1);
        }
        else
        {
            x--;
            T(10.0);
        }
        /*@i*/if (c)
        {
            x++;
            T(1.0f);
        }
        else
        {
            x--;
            T(1.0);
        }
        /*@j*/if (c)
        {
            x++;
            T(1.10m + x);
        }
        else
        {
            x--;
            T(1.1m + x);
        }
        /*@k*/if (c)
        {
            x++;
            T((x));
        }
        else
        {
            x--;
            T(x);
        }
        /*@l*/if (c)
        {
            x++;
            T(x+1);
        }
        else
        {
            x--;
            T(x + 1);
        }
    }
}
