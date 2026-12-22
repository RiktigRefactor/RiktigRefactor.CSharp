// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h Q
// ATTACK i Q
// ATTACK j Q
using System;
using System.Collections.Generic;
using System.Linq;
static class Fn { public static int One() => 1; public static int Two() => 2; }
class My
{
    public static List<Delegate> All = new();
    public My Select(Func<int, int> f) { All.Add(f); return this; }
    public My Where(Func<int, bool> f) { All.Add(f); return this; }
    public My OrderBy(Func<int, int> f) { All.Add(f); return this; }
    public My SelectMany(Func<int, My> f, Func<int, int, int> g) { All.Add(g); return this; }
    public My GroupBy(Func<int, int> f) { All.Add(f); return this; }
    public My Join(My o, Func<int, int> a, Func<int, int> b, Func<int, int, int> c) { All.Add(c); return this; }
    public My Cast<T>() => this;
}
class P
{
    public static Func<int> /*@a*/A() => new Func<int>(Fn.One);
    public static Func<int> /*@b*/B() => new(Fn.One);
    public static Func<int> /*@c*/C(bool b) { Func<int> f = b ? Fn.One : Fn.Two; return f; }
    public static Delegate /*@d*/D(My m) { My.All.Clear(); var r = from x in m orderby x select x; return My.All[0]; }
    public static Delegate /*@e*/E(My m) { My.All.Clear(); var r = from x in m from y in m select x + y; return My.All[0]; }
    public static Delegate /*@f*/F(My m) { My.All.Clear(); var r = from x in m group x by x; return My.All[0]; }
    public static Delegate /*@g*/G(My m) { My.All.Clear(); var r = from x in m join y in m on x equals y select x; return My.All[0]; }
    public static Delegate /*@h*/H(My m) { My.All.Clear(); var r = from x in m where x > 1 where x < 5 select x; return My.All[1]; }
    public static Delegate /*@i*/I(My m) { My.All.Clear(); var r = from int x in m select x + 1; return My.All[0]; }
    public static Delegate /*@j*/J(My m) { My.All.Clear(); var r = from x in m select x into z select z + 1; return My.All[0]; }
    public static Delegate /*@k*/K(My m) { My.All.Clear(); var r = from x in m select x + 1; return My.All[0]; }
    public static Func<int> Stay() => () => 10;
    public static Func<int> Stay2() => Fn.One;
}
class Q { public static Func<int> Stay() => () => 10; public static Func<int> Stay2() => Fn.One; }
class Prog
{
    static string T(Delegate d) => ReferenceEquals(d.Target, P.Stay().Target) + "/" + ReferenceEquals(d.Target, Q.Stay().Target) + "/" + ReferenceEquals(d, P.Stay2()) + "/" + ReferenceEquals(d, Q.Stay2());
    static void Main()
    {
        var m = new My();
        Console.WriteLine(string.Join(" ", new[] { T(P.A()), T(P.B()), T(P.C(true)), T(P.D(m)), T(P.E(m)), T(P.F(m)), T(P.G(m)), T(P.H(m)), T(P.I(m)), T(P.J(m)), T(P.K(m)) }));
    }
}
