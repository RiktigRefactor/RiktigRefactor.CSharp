// ATTACK lit -
// ATTACK zero -
// ATTACK fs -
// ATTACK lam -
// ATTACK tup -
// ATTACK cond -
// ATTACK nameofv -
// ATTACK arr -
// ATTACK ch -
// ATTACK neg -
// ATTACK mg -
// ATTACK callerexpr -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
enum Col { None = 0, Red = 1 }
static class Program
{
    static void W(object? s) => Console.WriteLine(s);
    static void Ov(byte b) => W("byte");
    static void Ov(long l) => W("long");
    static void En(Col c) => W("Col");
    static void En(object o) => W("object");
    static void Fs(FormattableString f) => W("FS " + f.Format);
    static void Fs(object o) => W("obj " + o);
    static void Dl(Func<long> f) => W("long");
    static void Dl(Delegate d) => W("delegate " + d.GetType().Name);
    static void Tp((long, object) t) => W("long " + t.Item2.GetType().Name);
    static void Tp(object o) => W("object " + o.GetType());
    static void Cl(ReadOnlySpan<int> s) => W("span");
    static void Cl(IEnumerable<int> s) => W("enumerable");
    static void Sb(sbyte c) => W("sbyte");
    static void Sb(int c) => W("int");
    static int One() => 1;
    static void Check(bool b, [CallerArgumentExpression("b")] string text = "") { Console.WriteLine(text); }
    static void Main()
    {
        int n = 3;
        bool b = n > 2;
        var /*@lit*/v = 5;
        Ov(v);
        var /*@zero*/z = 0;
        En(z);
        var /*@fs*/s = $"n={n}";
        Fs(s);
        var /*@lam*/f = () => 1;
        Dl(f);
        var /*@tup*/t = (1, 2);
        Tp(t);
        var /*@cond*/c = b ? 1 : 2;
        Ov(c);
        var /*@nameofv*/pt = (X: 1, Y: 2).X;
        W(nameof(pt));
        var /*@arr*/a = new[] { 1, 2 };
        Cl(a);
        var /*@ch*/ch = 'a';
        W(ch + 1);
        var /*@neg*/m = -1;
        Sb(m);
        var /*@mg*/g = One;
        Dl(g);
        var /*@callerexpr*/ok = n > 2;
        Check(ok);
    }
}
