// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int Sub(int x, int y) => x - y;
    static int Neg(int x) => -x;
    static int Add(int x, int y) => x + y;
    static bool Eq(int x, int y) => x == y;
    static bool Cond(bool c) => c ? false : true;
    static int Pick(bool c, int x) => c ? x : -x;
    static int? Maybe(int? x, int? y) => x ?? y;
    static int Assign(int v) => field = v;
    static int field;
    static object Obj(int x) => (object)x;
    static int Sh(int x) => x << 1;
    static void Main()
    {
        int p = 10, q = 3, r = 2;
        var a = p - /*@a*/Sub(q, r);
        L(a);
        var b = p / /*@b*/Add(q, r) * 2;
        L(b);
        var c = -/*@c*/Neg(p);
        L(c);
        var d = /*@d*/Neg(p).ToString();
        L(d);
        long e = (long)/*@e*/Add(int.MaxValue, r);
        L(e);
        var f = !/*@f*/Eq(q, r);
        L(f);
        var g = /*@g*/Cond(true) ? 1 : 2;
        L(g);
        var h = $"{/*@h*/Pick(true, q)}";
        L(h);
        var i = /*@i*/Maybe(null, r) ?? 7;
        L(i);
        var j = /*@j*/Assign(4) + 1;
        L(j + field);
        var k = /*@k*/Obj(q).GetType().Name;
        L(k);
        var l = 1 + /*@l*/Sh(q);
        L(l);
        var m = /*@m*/Pick(false, q) * 2;
        L(m);
        var n = p % /*@n*/Sub(q, r) + /*@o*/Sub(p, q) - /*@p*/Sub(q, r);
        L(n);
    }
}
