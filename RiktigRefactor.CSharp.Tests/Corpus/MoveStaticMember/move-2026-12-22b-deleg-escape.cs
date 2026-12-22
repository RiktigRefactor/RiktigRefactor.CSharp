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
// ATTACK k Q
// ATTACK l Q
// ATTACK m Q
// ATTACK n Q
// ATTACK o Q
// ATTACK p Q
// ATTACK q Q
// ATTACK r Q
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class My
{
    public static Delegate? Last;
    public My Select(Func<int, int> f) { Last = f; return this; }
    public My Where(Func<int, bool> f) { Last = f; return this; }
}
class P
{
    public static Func<int>? cache;
    public static Func<int> /*@a*/A() => new[] { 1 }.Select(x => (Func<int>)(() => 1)).First();
    public static Func<int> /*@b*/B() => Enumerable.Repeat<Func<int>>(() => 1, 1).First();
    public static Delegate /*@c*/C() => Delegate.Combine(null, (Func<int>)(() => 1))!;
    public static object /*@d*/D() { Func<int> f = () => 1; return f.Target!; }
    public static Func<int> /*@e*/E() { Func<int> f = () => 1; var g = f; return g; }
    public static void /*@f*/F() { P.cache ??= () => 1; }
    public static int /*@g*/G(List<Func<int>> sink) { sink.Add(() => 1); return 0; }
    public static Func<int, int> /*@h*/H() => new Func<int, int>[] { x => x }[0];
    public static (Func<int>, int) /*@i*/I() => (() => 1, 2);
    public static void /*@j*/J(out Func<int> o) { o = () => 1; }
    public static object /*@k*/K() => (object)(Func<int>)(() => 1);
    public static Func<int> /*@l*/L() => Task.FromResult<Func<int>>(() => 1).Result;
    public static Delegate /*@m*/M() { var m = new My(); var r = from x in m select x + 1; return My.Last!; }
    public static Delegate /*@n*/N() { var m = new My(); m.Select(x => x + 1); return My.Last!; }
    public static Delegate /*@o*/O() { var m = new My(); var r = from x in m where x > 0 select x; return My.Last!; }
    public static Func<int, int> /*@p*/Pp() { var d = new Dictionary<int, Func<int, int>> { [0] = x => x }; return d[0]; }
    public static IEnumerable<Func<int>> /*@q*/Qq() => new[] { 1 }.Select<int, Func<int>>(x => () => 2);
    public static Comparison<int> /*@r*/R() { Comparison<int> c = (a, b) => 0; Array.Sort(new[] { 1 }, c); return c; }
    public static Func<int> Stay() => () => 10;
}
class Q { public static Func<int> Stay() => () => 10; }
class Prog
{
    static string T(object? a) { var t = a is Delegate d ? d.Target : a; return ReferenceEquals(t, P.Stay().Target) + "/" + ReferenceEquals(t, Q.Stay().Target); }
    static void Main()
    {
        P.F(); var sink = new List<Func<int>>(); P.G(sink); P.J(out var j);
        Console.WriteLine(string.Join(" ", new[] { T(P.A()), T(P.B()), T(P.C()), T(P.D()), T(P.E()), T(P.cache), T(sink[0]), T(P.H()), T(P.I().Item1), T(j), T(P.K()), T(P.L()), T(P.M()), T(P.N()), T(P.O()), T(P.Pp()), T(P.Qq().First()), T(P.R()) }));
    }
}
