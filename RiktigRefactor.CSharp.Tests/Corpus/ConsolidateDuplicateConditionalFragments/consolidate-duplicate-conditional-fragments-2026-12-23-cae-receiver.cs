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
// ATTACK l -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    class Q : System.Collections.IEnumerable {
        public Q(string v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) => T("ctor " + v + "|" + e + "|");
        public int this[string v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null] { get { T("get " + v + "|" + e + "|"); return 1; } set { T("set " + v + "|" + e + "|"); } }
        public System.Collections.IEnumerator GetEnumerator() => throw new Exception();
        public static void Dlg(string v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) => T("dlg " + v + "|" + e + "|");
        public static string operator +(Q a, string b) => b;
    }
    class L : System.Collections.IEnumerable {
        public void Add(string v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) => T("add " + v + "|" + e + "|");
        public System.Collections.IEnumerator GetEnumerator() => throw new Exception();
    }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        var s = "abc";
        /*@a*/if (c)
        {
            T("t");
            s
                .Trim()
                .Ext();
        }
        else
        {
            T("f");
            s
                .Trim()
                .Ext();
        }
        /*@b*/if (c)
        {
            T("t");
            new Q(s +
                "x");
        }
        else
        {
            T("f");
            new Q(s +
                "x");
        }
        var q = new Q(s);
        /*@d*/if (c)
        {
            T("t");
            T(q[s +
                "y"]);
        }
        else
        {
            T("f");
            T(q[s +
                "y"]);
        }
        /*@e*/if (c)
        {
            T("t");
            q[s +
                "y"] = 1;
        }
        else
        {
            T("f");
            q[s +
                "y"] = 1;
        }
        /*@f*/if (c)
        {
            T("t");
            T(new L { s +
                "z" });
        }
        else
        {
            T("f");
            T(new L { s +
                "z" });
        }
        /*@g*/if (c)
        {
            T("t");
            Loc(s +
                "w");
        }
        else
        {
            T("f");
            Loc(s +
                "w");
        }
        /*@h*/if (c)
        {
            T("t");
            Q r = new(s +
                "x");
        }
        else
        {
            T("f");
            Q r = new(s +
                "x");
        }
        Q r2;
        /*@i*/if (c)
        {
            T("t");
            r2 = new(s +
                "x");
        }
        else
        {
            T("f");
            r2 = new(s +
                "x");
        }
        /*@j*/if (c)
        {
            T("t");
            Q.Dlg(s +
                "x");
        }
        else
        {
            T("f");
            Q.Dlg(s +
                "x");
        }
        /*@k*/if (c)
        {
            T("t");
            ArgumentOutOfRangeException.ThrowIfNegative(s.Length +
                1);
            try { ArgumentNullException.ThrowIfNull(c ? null :
                (object?)null); } catch (Exception e) { T(e.Message); }
        }
        else
        {
            T("f");
            ArgumentOutOfRangeException.ThrowIfNegative(s.Length +
                1);
            try { ArgumentNullException.ThrowIfNull(c ? null :
                (object?)null); } catch (Exception e) { T(e.Message); }
        }
        /*@l*/if (c)
        {
            T("t");
            T(q + (s +
                "op"));
        }
        else
        {
            T("f");
            T(q + (s +
                "op"));
        }
        void Loc(string v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) => T(v + "|" + e + "|");
    }
}

static class X { public static void Ext(this string v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) => Console.WriteLine(v + "|" + e + "|"); }