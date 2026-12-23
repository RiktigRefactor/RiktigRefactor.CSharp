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
        for (int i = 0; i < 6; i++)
        {
            /*@a*/if (i % 2 == 0)
            {
                x += i;
                continue;
            }
            else
            {
                x -= 1;
                continue;
            }
        }
        T(x);
        for (int i = 0; i < 6; i++)
        {
            /*@b*/if (i == 3 == c)
            {
                x += i;
                break;
            }
            else
            {
                x -= 1;
                break;
            }
        }
        T(x);
        while (true)
        {
            /*@d*/if (c)
            {
                x += 3;
                goto Done;
            }
            else
            {
                x -= 1;
                goto Done;
            }
        }
        Done:
        T(x);
        do
        {
            /*@e*/if (x > 100)
            {
                if (c) break;
                x += 3;
                continue;
            }
            else
            {
                if (x > 50) return;
                x += 30;
                continue;
            }
        } while (x < 200);
        T(x);
        /*@f*/if (c)
        {
            T("t");
            return;
        }
        else
        {
            T("f");
            return;
        }
    }
}
