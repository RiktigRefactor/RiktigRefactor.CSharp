// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
interface I {
    int V { get; }
    int Twice() => /*[a*/V * 2/*]a*/;
    int Thrice() { int r = 0; /*[b*/r += V; r += Helper();/*]b*/ return r; }
    private int Helper() => V * 2;
    static int SV => 5;
    int Mix() => /*[c*/SV + V + Twice()/*]c*/;
    protected int Prot() => 3;
    int UseProt() => /*[d*/Prot() + V/*]d*/;
}
interface IAdd<T> where T : IAdd<T> { static abstract T operator +(T a, T b); static abstract T Zero { get; } static virtual string Name() => "base"; }
struct Num : IAdd<Num> { public int v; public static Num operator +(Num a, Num b) => new Num { v = a.v + b.v }; public static Num Zero => new Num(); public static string Name() => "num"; }
class Impl : I { public int V => 4; }
class P {
    static T Sum<T>(T a, T b) where T : IAdd<T> { var r = /*[e*/a + b + T.Zero/*]e*/; Console.WriteLine(/*[f*/T.Name()/*]f*/); return r; }
    static void Main() { I i = new Impl(); Console.WriteLine(i.Twice() + i.Thrice() + i.Mix() + i.UseProt()); Console.WriteLine(Sum(new Num { v = 1 }, new Num { v = 2 }).v); }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
