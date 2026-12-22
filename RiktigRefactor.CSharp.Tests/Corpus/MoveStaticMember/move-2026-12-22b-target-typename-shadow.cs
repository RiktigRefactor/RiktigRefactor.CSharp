// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Outer.Q2
// ATTACK f Q3
using System;
struct B { public string F() => "B.F instance"; }
class A { public static string F() => "A.F static"; }
class Gen<T> { public static string F() => "Gen<T>.F"; }
class P
{
    public static B /*@a*/A;
    public static B /*@b*/A2 => default;
    public static string /*@c*/Gen(int x) => "moved Gen";
    public static string /*@d*/nameof(object x) => "moved nameof";
    public static string /*@e*/Helper(long x) => "moved Helper";
    public static string /*@f*/Helper3(long x) => "moved Helper3";
}
class Q
{
    public static void Run()
    {
        Console.WriteLine(A.F());
        Console.WriteLine(Gen<int>.F());
        int v = 0;
        Console.WriteLine(nameof(v));
    }
    class Inner { public static void Run2() { Console.WriteLine(A.F()); } }
}
class Outer
{
    static string Helper(int x) => "outer Helper";
    public class Q2 { public static void Run() { Console.WriteLine(Helper(1)); } }
}
class Q3 { }
class D3 : Q3
{
    public static void Run() { Console.WriteLine(Helper3(1)); }
    class N { public static string Go() => Helper3(1); }
    static string Helper3(object o) => "D3 obj";
}
static class Ext { public static string Helper3(this int x, int y) => "ext"; }
class Prog { static void Main() { Q.Run(); Outer.Q2.Run(); D3.Run(); Console.WriteLine(P.A.F() + P.A2.F() + P.Gen(1) + P.nameof(1) + P.Helper(1) + P.Helper3(1)); } }
