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
        /*@a*/if (c)
        {
            x++;
            T(@"a
#if false
b
#endif
" + x);
        }
        else
        {
            x--;
            T(@"a
#if false
b
#endif
" + x);
        }
        /*@b*/if (c)
        {
            x++;
            T("""
                #region
                  // not a comment
                /* nor this
                """ + x);
        }
        else
        {
            x--;
            T("""
                #region
                  // not a comment
                /* nor this
                """ + x);
        }
        /*@d*/if (c)
        {
            x++;
            T("//" + x); // c
        }
        else
        {
            x--;
            T("//" + x); // c
        }
        /*@e*/if (c)
        {
            x++;
            T("//" + x); // c "
        }
        else
        {
            x--;
            T("//" + x); // d "
        }
        /*@f*/if (c)
        {
            x++;
            T("/*" + x + @"
            */");
        }
        else
        {
            x--;
            T("/*" + x + @"
            */");
        }
    }
}
