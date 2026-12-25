// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
// ATTACK g second
// ATTACK h second
// ATTACK i second
// ATTACK j second
// ATTACK k second
// ATTACK l second
// ATTACK m second
// ATTACK n second
// ATTACK o second
// ATTACK p second
// ATTACK q second
// ATTACK r second
// ATTACK s second
// ATTACK t second
// ATTACK u second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        byte b = 1; /*@a*/b = 2; Show(b);
        var l = 1L; /*@b*/l = 2; Show(l);
        object o = 1; /*@c*/o = "s"; Show(o);
        var s = "a"; /*@d*/s = null; Show(s);
        var i = 1; /*@e*/i = 3; Show(i);
        dynamic d = 1; /*@f*/d = "s"; Show(d);
        Func<int, int> f = q => q; /*@g*/f = q => q + 1; L(f(1));
        var g = (int q) => q; /*@h*/g = q => q + 2; L(g(1));
        int? n = 1; /*@i*/n = 4; Show(n);
        int[] a = { 1 }; /*@j*/a = [2, 3]; L(a.Length);
        Span<int> p = stackalloc int[1]; /*@k*/p = stackalloc int[2]; L(p.Length);
        (int A, string B) t = (1, "x"); /*@l*/t = (2, "y"); L(t.A + t.B);
        var u = (A: 1, B: 2); /*@m*/u = (3, 4); L(u.A + u.B);
        var e = new { X = 1 }; /*@n*/e = new { X = 2 }; L(e.X);
        IEnumerable<int> q1 = new[] { 1 }; /*@o*/q1 = new List<int> { 1, 2 }; Show(q1);
        var c = 'a'; /*@p*/c = (char)98; Show(c);
        nint z = 1; /*@q*/z = 2; Show(z);
        var v = new List<int>(); /*@r*/v = new(); L(v.Count);
        var w = true ? 1 : 2; /*@s*/w = false ? 1 : 2; Show(w);
        decimal m1 = 1; /*@t*/m1 = 2; Show(m1);
        var dt = new DateTime(1); /*@u*/dt = default; Show(dt);
    }
    static void Show(byte x) => L("byte" + x);
    static void Show(int x) => L("int" + x);
    static void Show(long x) => L("long" + x);
    static void Show(char x) => L("char" + x);
    static void Show(decimal x) => L("decimal" + x);
    static void Show(string x) => L("string" + x);
    static void Show(IEnumerable<int> x) => L("seq" + x.Count());
    static void Show(int[] x) => L("arr" + x.Length);
    static void Show(object x) => L("object" + x);
}
