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
using System.Threading.Tasks;
static class Fn { public static int One() => 1; public static int Id(int x) => x; }
class P
{
    public static Func<int> /*@a*/A() => () => 1;
    public static Func<int> /*@b*/B() => Fn.One;
    public static Func<int> /*@c*/C => static () => 2;
    public static Func<int> /*@d*/D() { int L() => 3; return L; }
    public static Func<T, T> /*@e*/E<T>() => x => x;
    public static IEnumerable<Func<int>> /*@f*/F() { yield return () => 4; }
    public static async Task<Func<int>> /*@g*/G() { await Task.Yield(); return () => 5; }
    public static Func<int> /*@h*/H() => delegate { return 6; };
    public static int /*@i*/I(int[] a) => a.Select(x => x + 1).Sum();
    public static Func<int, int> /*@j*/J<T>() => Fn.Id;
    public static Func<int> Stay() => () => 10;
    public static Func<int> Stay2() => Fn.One;
    public static Func<int, int> Stay3<T>() => Fn.Id;
    public static Func<T, T> Stay4<T>() => x => x;
}
class Q
{
    public static Func<int> Stay() => () => 10;
    public static Func<int> Stay2() => Fn.One;
    public static Func<int, int> Stay3<T>() => Fn.Id;
    public static Func<T, T> Stay4<T>() => x => x;
}
class Prog
{
    static bool T(Delegate a, Delegate b) => ReferenceEquals(a.Target, b.Target);
    static void Main()
    {
        Console.WriteLine(T(P.A(), P.Stay()) + " " + T(P.A(), Q.Stay()));
        Console.WriteLine(ReferenceEquals(P.B(), P.Stay2()) + " " + ReferenceEquals(P.B(), Q.Stay2()));
        Console.WriteLine(T(P.C, P.Stay()) + " " + T(P.C, Q.Stay()));
        Console.WriteLine(T(P.D(), P.Stay()) + " " + T(P.D(), Q.Stay()));
        Console.WriteLine(T(P.E<int>(), P.Stay4<int>()) + " " + T(P.E<int>(), Q.Stay4<int>()));
        Console.WriteLine(T(P.F().First(), P.Stay()) + " " + T(P.F().First(), Q.Stay()));
        Console.WriteLine(T(P.G().Result, P.Stay()) + " " + T(P.G().Result, Q.Stay()));
        Console.WriteLine(T(P.H(), P.Stay()) + " " + T(P.H(), Q.Stay()));
        Console.WriteLine(P.I(new[] { 1 }));
        Console.WriteLine(ReferenceEquals(P.J<int>(), P.Stay3<int>()) + " " + ReferenceEquals(P.J<int>(), Q.Stay3<int>()));
    }
}
