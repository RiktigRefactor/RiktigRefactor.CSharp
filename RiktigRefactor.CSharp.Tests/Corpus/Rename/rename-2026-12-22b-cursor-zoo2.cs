// ATTACK a Zz
// ATTACK b Zz
// ATTACK c Zz
// ATTACK d Zz
// ATTACK e Zz
// ATTACK f Zz
// ATTACK g Zz
// ATTACK h Zz
// ATTACK i Zz
// ATTACK j Zz
// ATTACK k Zz
// ATTACK l Zz
// ATTACK m Zz
// ATTACK n Zz
// ATTACK o Zz
// ATTACK p Zz
// ATTACK q Zz
// ATTACK r Zz
// ATTACK s Zz
// ATTACK t Zz
// ATTACK u Zz
// ATTACK v Zz
// ATTACK w Zz
// ATTACK x Zz
using System;
using System.Collections.Generic;
using System.Linq;
enum /*@a*/Color { /*@b*/Red, Green = /*@c*/Red + 1 }
delegate int /*@d*/Del(int /*@e*/arg);
record /*@f*/Rec(int /*@g*/A, string B) { public int /*@h*/A2 => A; }
record struct RS(int /*@i*/Q);
class Prim(int /*@j*/seed) { public int Next() => seed++; }
interface IA { static abstract int /*@k*/SA(); int /*@l*/DIM() => 1; }
struct Impl : IA { public static int SA() => 5; }
class P
{
    static int Use<T>() where T : IA => T./*@m*/SA();
    static unsafe void Main()
    {
        var r = new Rec(1, "b");
        var (/*@n*/da, db) = r;
        Console.WriteLine(da + db + r.A2 + new RS(2).Q + new Prim(3).Next() + Use<Impl>() + (int)Color.Green);
        Del d = /*@o*/z => z + 1;
        Console.WriteLine(d(/*@p*/arg: 1));
        int /*@q*/Local(int v) => v * 2;
        Console.WriteLine(Local(2));
        foreach (var /*@r*/item in new[] { 1 }) Console.WriteLine(item);
        try { throw new Exception("e"); } catch (Exception /*@s*/ex) when (ex.Message == "e") { Console.WriteLine(ex.Message); }
        object o = 5;
        if (o is int /*@t*/pv and > 2) Console.WriteLine(pv);
        Console.WriteLine(o switch { int /*@u*/sv => sv, _ => 0 });
        var an = new { /*@v*/Prop = 1 };
        Console.WriteLine(an.Prop);
        Console.WriteLine(string.Join(",", from /*@w*/n in new[] { 1, 2 } group n by n % 2 into /*@x*/g select g.Key));
    }
}
