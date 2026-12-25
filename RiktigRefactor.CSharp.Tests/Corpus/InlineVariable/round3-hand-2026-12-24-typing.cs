// ATTACK longv -
// ATTACK objv -
// ATTACK ifacev -
// ATTACK basev -
// ATTACK objeq -
// ATTACK mulv -
// ATTACK divv -
// ATTACK charv -
// ATTACK nullv -
// ATTACK dynv -
// ATTACK floatv -
// ATTACK fsv -
// ATTACK lamv -
// ATTACK enumv -
// ATTACK tupv -
// ATTACK nulbv -
// ATTACK varlong -
// ATTACK constv -
using System;
interface IFoo { string M(); }
class Foo : IFoo { public string M() => "class"; string IFoo.M() => "iface"; }
class Base { public string N() => "base"; }
class Derived : Base { public new string N() => "derived"; }
enum Col { None = 0, Red = 1 }
static class Program
{
    static void W(object? s) => Console.WriteLine(s);
    static void Ov(int b) => W("int"); static void Ov(long l) => W("long"); static void Ov(object l) => W("object"); static void Ov(char l) => W("char");
    static void Ov(FormattableString l) => W("fs");
    static void Nu(string? s) => W("string"); static void Nu(Uri? o) => W("uri");
    static void Dl(Func<long> f) => W("long"); static void Dl(Func<int> d) => W("int");
    static void En(Col c) => W("Col"); static void En(int o) => W("int");
    static void Main()
    {
        int i = 1_000_000, j = 3;
        long /*@longv*/l = i; Ov(l);
        object /*@objv*/o = i; Ov(o);
        IFoo /*@ifacev*/f = new Foo(); W(f.M());
        Base /*@basev*/bs = new Derived(); W(bs.N());
        object /*@objeq*/s1 = new string('a', 2); W(s1 == (object)"aa");
        long /*@mulv*/m = i; W(m * i);
        double /*@divv*/dv = j; W(dv / 2);
        int /*@charv*/c = 'a'; W("" + c);
        string? /*@nullv*/nv = null; Nu(nv);
        dynamic /*@dynv*/dy = i; W(dy.ToString().Length);
        float /*@floatv*/fl = 16777217; W(fl + 1 == 16777218);
        FormattableString /*@fsv*/fs = $"{i}"; Ov(fs);
        Func<long> /*@lamv*/lam = () => 1; Dl(lam);
        int /*@enumv*/ev = 0; En(ev);
        (long, long) /*@tupv*/tp = (i, i); W(tp.Item1 * tp.Item2);
        int? /*@nulbv*/nb = j; W(nb.GetType());
        var /*@varlong*/vl = (long)i; W(vl * i);
        const int /*@constv*/K = 0; En(K);
    }
}
