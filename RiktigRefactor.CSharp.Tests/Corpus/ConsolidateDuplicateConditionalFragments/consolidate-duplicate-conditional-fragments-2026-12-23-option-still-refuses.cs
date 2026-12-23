// ATTACK a - --allow-caller-info-changes
// ATTACK b - --allow-caller-info-changes
// ATTACK d - --allow-caller-info-changes
// ATTACK e - --allow-caller-info-changes
// ATTACK f - --allow-caller-info-changes
// ATTACK g - --allow-caller-info-changes
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int n = 100;
    static bool G(out int v) { v = 7; return true; }
    static void Chk(bool b, [System.Runtime.CompilerServices.CallerArgumentExpression("b")] string? e = null) => T(b + "|" + e + "|");
    class D : IDisposable { public void Dispose() => T("dispose"); }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        var acts = new List<Action>();
        for (int i = 0; i < 2; i++)
        {
            /*@a*/if (i == 0)
            {
                T("t");
                acts.Add(() => { });
            }
            else
            {
                T("f");
                acts.Add(() => { });
            }
        }
        T(new HashSet<Action>(acts).Count);
        /*@b*/if (c)
        {
            using var d = new D();
            T("S");
        }
        else
        {
            T("S");
        }
        /*@d*/if (c)
        {
            T("t");
            if (G(out var n)) T(n);
        }
        else
        {
            T("f");
            if (G(out var n)) T(n);
        }
        T(n);
        /*@e*/if (c)
        {
            L: using var d = new D();
            T("S");
        }
        else
        {
            T("S");
        }
        /*@f*/if (c)
        {
            T("t");
            T("S"); // one
        }
        else
        {
            T("S"); // two
        }
        /*@g*/if (c)
        {
            T("t");
            T("S");
        }
        else if (!c)
        {
            T("S");
        }
        /*@h*/if (c)
        {
            T("t");
            Chk(n  ==  1);
        }
        else
        {
            T("f");
            Chk(n == 1);
        }
    }
}
