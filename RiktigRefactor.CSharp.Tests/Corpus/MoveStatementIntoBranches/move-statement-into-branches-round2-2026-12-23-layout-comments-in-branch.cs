// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void Run(bool c)
    {
        if (c)
        {
            T("1t"); // last
        }
        else
        {
            T("1e");
            // dangling comment
        }
        // about S
        /*@a*/T("A"); // tail
        if (c)
        {
            // only a comment
        }
        else
        {
            /* block */
        }

        /* lead */ /*@b*/T("B");
        if (c) { // open comment
            T("3t"); }
        else { /* c */ }
        /*@c*/T("C" /* inner // */); // end */
        if (c)
        {
            T("4t");
            /* unfinished
               comment } else { */
        }
        else
        {
            T("4e"); /* } */
        }
        /*@d*/T("D"); /* multi
        line trailing */ T("D2");
        if (c)
        {
            T("5t");
        } // after then
        else // before else block
        {
            T("5e");
        } // after else
        /*@e*/T("E");
    }
    static void Main() { Run(true); Run(false); }
}
