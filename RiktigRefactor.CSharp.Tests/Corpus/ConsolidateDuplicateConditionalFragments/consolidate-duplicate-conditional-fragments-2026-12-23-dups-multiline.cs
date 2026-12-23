// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
// ATTACK a4 -
// ATTACK a5 -
// ATTACK a6 -
// ATTACK a7 -
// ATTACK a8 -
// ATTACK a9 -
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
        /*@a0*/if (c)
        {
            x += 1;
            T(x +
                1 +
                    2);
        }
        else
        {
            x -= 2;
            T(x +
                1 +
                    2);
        }
        /*@a1*/if (c)
        {
            x += 2;
            if (x > 0)
            {
                T("p");
            }
            else
            {
                T("n");
            }
        }
        else
        {
            x -= 3;
            if (x > 0)
            {
                T("p");
            }
            else
            {
                T("n");
            }
        }
        /*@a2*/if (c)
        {
            x += 3;
            foreach (var q in new[]
                     {
                         1,
                         2,
                     })
            {
                T(q);
            }
        }
        else
        {
            x -= 4;
            foreach (var q in new[]
                     {
                         1,
                         2,
                     })
            {
                T(q);
            }
        }
        /*@a3*/if (c)
        {
            x += 4;
            T(@"v
  w" +
                x);
        }
        else
        {
            x -= 5;
            T(@"v
  w" +
                x);
        }
        /*@a4*/if (c)
        {
            x += 5;
            T(
                x
            );
        }
        else
        {
            x -= 6;
            T(
                x
            );
        }
        /*@a5*/if (c)
        {
            x += 6;
            switch (x)
            {
                case > 0:
                    T("p");
                    break;
                default:
                    T(@"d
d2");
                    break;
            }
        }
        else
        {
            x -= 7;
            switch (x)
            {
                case > 0:
                    T("p");
                    break;
                default:
                    T(@"d
d2");
                    break;
            }
        }
        /*@a6*/if (c)
        {
            x += 7;
            T(x /* multi
                 line */ + 1);
        }
        else
        {
            x -= 8;
            T(x /* multi
                 line */ + 1);
        }
        /*@a7*/if (c)
        {
            x += 8;
            T(x // why
                + 1);
        }
        else
        {
            x -= 9;
            T(x // why
                + 1);
        }
        /*@a8*/if (c)
        {
            x += 9;
            try
            {
                T(x);
            }
            finally
            {
                T("f");
            }
        }
        else
        {
            x -= 10;
            try
            {
                T(x);
            }
            finally
            {
                T("f");
            }
        }
        /*@a9*/if (c)
        {
            x += 10;
            x = x
              > 0
            ? x
                        : -x;
        }
        else
        {
            x -= 11;
            x = x
              > 0
            ? x
                        : -x;
        }
        T("end " + x);
    }
}
