// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);
static bool G() { T("G"); return false; }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int x = 0;
        /*@a*/if (c)
        {
            /*@b*/if (x == 0)
            {
                x += 1;
                T(x);
            }
            else
            {
                x += 2;
                T(x);
            }
            T("S");
        }
        else
        {
            /*@d*/if (x == 0)
            {
                x += 3;
                T("S");
            }
            else if (x == 1)
            {
                T("S");
            }
            else
            {
                x += 4;
                T("S");
            }
            T("S");
        }
        /*@e*/if (c)
        {
            x++;
            if (x > 0) { T("p"); } else { T("n"); }
        }
        else
        {
            x--;
            if (x > 0) { T("p"); } else { T("n"); }
        }
        /*@f*/if (c)
        {
            x++;
            if (x > 0) { T("p"); }
            else { T("n"); }
        }
        else
        {
            x--;
            if (x > 0) { T("p"); } else { T("n"); }
        }
        /*@g*/if (c) { }
        else { }
        /*@h*/if (c)
        {
        }
        else
        {
        }
        /*@i*/if (c)
        {
            T(x);
        }
        else
        {
            T(x);
        }
        /*@j*/if (x++ > 0 | G())
        {
            T(x);
        }
        else
        {
            T(x);
        }
    }
}
