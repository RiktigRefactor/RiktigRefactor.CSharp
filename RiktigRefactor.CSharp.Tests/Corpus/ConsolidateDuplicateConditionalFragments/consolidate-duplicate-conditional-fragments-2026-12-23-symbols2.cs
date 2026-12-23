// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);
static string w = "fieldw"; static int u = 1000;
    static bool G(out int v) { v = 3; return true; }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c)
        {
            var t = (a: 1, b: 2);
            T(t.a);
        }
        else
        {
            var t = (b: 1, a: 2);
            T(t.a);
        }
        /*@b*/if (c)
        {
            var t = new { a = 1 };
            T(t.a);
        }
        else
        {
            var t = new { a = 1 };
            T(t.a);
        }
        Func<int, int> f;
        /*@d*/if (c)
        {
            f = v => v + 1;
            T(f(1));
        }
        else
        {
            f = v => v + 2;
            T(f(1));
        }
        /*@e*/if (c)
        {
            T("t");
            for (int i = 0; i < 2; i++) { int w = i; T(w); }
        }
        else
        {
            T("f");
            for (int i = 0; i < 2; i++) { int w = i; T(w); }
        }
        /*@f*/if (c)
        {
            T("t");
            { int w = 1; w++; T(w); }
        }
        else
        {
            T("f");
            { int w = 1; w++; T(w); }
        }
        /*@g*/if (c)
        {
            T("t");
            switch (c ? (object)1 : "s") { case int w: T(w); break; case string w: T(w); break; }
        }
        else
        {
            T("f");
            switch (c ? (object)1 : "s") { case int w: T(w); break; case string w: T(w); break; }
        }
        T(w);
        /*@h*/if (c)
        {
            T("t");
            try { throw new Exception("z"); } catch (Exception w) when (w.Message is { Length: var u } && u > 0) { T(w.Message + u); }
        }
        else
        {
            T("f");
            try { throw new Exception("z"); } catch (Exception w) when (w.Message is { Length: var u } && u > 0) { T(w.Message + u); }
        }
        T(w + u);
        /*@i*/if (c)
        {
            T("t");
            using (var w = new System.IO.MemoryStream()) T(w.Length);
        }
        else
        {
            T("f");
            using (var w = new System.IO.MemoryStream()) T(w.Length);
        }
        /*@j*/if (c)
        {
            T("t");
            unsafe { fixed (char* w = "abc") T(*w); }
        }
        else
        {
            T("f");
            unsafe { fixed (char* w = "abc") T(*w); }
        }
        /*@k*/if (c)
        {
            T("t");
            T(c switch { true when G(out var w) => w, _ => 0 });
        }
        else
        {
            T("f");
            T(c switch { true when G(out var w) => w, _ => 0 });
        }
        T(w);
    }
}
