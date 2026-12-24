// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void Run(bool c)
    {
        if (c)
        {
            T("1t"); // x         }         else         {             T("1e");         }         /*@a*/T("A"); // note         T("A2");
        if (c)
        {
            T("2t"); // x        }        else        {            T("2e");        }        /*@b*/T("B"); // note        T("B2");
        if (c)        {            T("3t"); // x        }        else        {            T("3e");        }        /*@c*/T("C"); // note        T("C2");    }
    static void Main() { Run(true); Run(false); }
}