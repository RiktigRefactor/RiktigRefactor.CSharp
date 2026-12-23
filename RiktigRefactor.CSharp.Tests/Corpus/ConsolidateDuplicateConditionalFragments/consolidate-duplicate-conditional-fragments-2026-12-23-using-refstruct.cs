// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    ref struct RS { string n; public RS(string n) { this.n = n; } public void Dispose() => T("dispose " + n); }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c)
        {
            using var d = new RS("a");
            T("S");
        }
        else
        {
            T("S");
        }
        /*@b*/if (c)
        {
            using scoped var d = new RS("b");
            T("S");
        }
        else
        {
            T("S");
        }
    }
}
