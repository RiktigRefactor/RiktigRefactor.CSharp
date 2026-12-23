// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static string Mk(string s) { T("mk"); return s; }
    class D : IDisposable { string n; public D(string n) { this.n = n; } public void Dispose() => T("dispose " + n); }
    static void Main()
    {
        try { Run(true); } catch (Exception e) { T(e.Message); } try { Run(false); } catch (Exception e) { T(e.Message); }
    }
    static void Run(bool c)
    {

        for (int i = 0; i < 2; i++)
        {
            /*@a*/if (c)
            {
                L: using var d = new D("a" + i);
                continue;
            }
            else
            {
                continue;
            }
        }
        /*@b*/if (c)
        {
            L: using var d = new D("b");
            throw new Exception(Mk("x"));
        }
        else
        {
            throw new Exception(Mk("x"));
        }
    }
}
