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

    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int x = 0;
        x = 1; /*@a*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
        try { /*@b*/if (c)
            {
                x++;
                T(@"q
  r" + x);
            }
            else
            {
                x--;
                T(@"q
  r" + x);
            }
        } finally { T("fin"); }
        /* lead */ /*@d*/if (c)
        {
            x++;
            T(x);
        }
        else
        {
            x--;
            T(x);
        }
/*@e*/if (c)
{
x++;
T(x +
1);
}
else
{
x--;
T(x +
1);
}
                                /*@f*/if (c)
                                {
                                    x++;
                                    T(x +
                                        1);
                                }
        else
        {
            x--;
            T(x +
                1);
        }
        T("end");
    }
}
