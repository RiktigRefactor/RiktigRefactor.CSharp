// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void Run(bool c)
    {
        if (c) {
            T("1t");
        } else if (!c) {
            T("1ei");
        } else {
            T("1e");
        }
        /*@a*/T("A");
        if (c)
        {
            T("2t"); }
        else
        {
            T(@"2e
        }"); /* } */ }
        /*@b*/T("B");
        if (c)
          {
          T("3t");
          }
        else
              {
                  T("3e");
              }

        // lead 1

        // lead 2
        /*@c*/T("C");

        // after
        if (c)
        {
            T("4t");
        } T("x"); if (c) { T("4t2");
        }
        else
        {
            if (c) { } else { }
        }
        /*@d*/T("D");
        if (c)
        {
            T("5t");
        }
        else
        {
            T("5e");
        }
        /*@e*/T("E"
            + "e2"
                + @"
  e3"
        );
        if (c)
        {
            T("6t");
        }
        else
        {
            T("6e");
        }
        /*@f*/
        T("F");
        if (c)
        {
            T("7t");
        }
        else
        {
            T("7e");
        }
        /*@g*/T("G"); /* trailing block */ // and line
    }
    static void Main() { Run(true); Run(false); }
}
