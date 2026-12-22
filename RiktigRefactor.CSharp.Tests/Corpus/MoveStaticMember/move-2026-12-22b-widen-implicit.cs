// ATTACK a Q --widen-accessibility
// ATTACK b Q --widen-accessibility
// ATTACK c Q --widen-accessibility
// ATTACK d Q --widen-accessibility
// ATTACK e Q --widen-accessibility
// ATTACK f Q --widen-accessibility
// ATTACK g Q --widen-accessibility
// ATTACK h Q --widen-accessibility
// ATTACK i Q --widen-accessibility
// ATTACK j Q --widen-accessibility
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P : IEnumerable
{
    void Ping() => Console.WriteLine("instance Ping");
    void Deconstruct(out int a, out int b) { a = 1; b = 2; }
    void Add(int x) => Console.WriteLine("instance Add");
    TaskAwaiter<int> GetAwaiter() => Task.FromResult(1).GetAwaiter();
    P Select(Func<int, int> f) { Console.WriteLine("instance Select"); return this; }
    IEnumerator<int> GetEnumerator() { yield return 1; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 100; }
    P(int x) { Console.WriteLine("P(int)"); }
    public P(long x) { Console.WriteLine("P(long)"); }
    static string F(int x) => "F(int)";
    public static string F(long x) => "F(long)";
    int this[int i] => 1;
    public int this[long i] => 100;
    class Secret { public static string Who() => "P.Secret"; }
    void Run(int x) => Console.WriteLine("Run(int)");
    public void Run(long x) => Console.WriteLine("Run(long)");
    static int count = 3;
    public static void /*@a*/A(P p) { p.Ping(); }
    public static void /*@b*/B(P p) { p.Deconstruct(out var a, out var b); Console.WriteLine(a + b); }
    public static void /*@c*/C(P p) { p.Add(1); }
    public static void /*@d*/D(P p) { Console.WriteLine(p.GetAwaiter().GetResult()); }
    public static void /*@e*/E(P p) { p.Select(x => x); }
    public static void /*@f*/Ff() { new P(1); }
    public static void /*@g*/G() { Console.WriteLine(F(1)); }
    public static void /*@h*/H(P p) { Console.WriteLine(p[0]); }
    public static void /*@i*/I() { Console.WriteLine(Secret.Who()); }
    public static void /*@j*/J(P p) { p.Run(1); Console.WriteLine(count); }
    public class DD : X.Y { }
}
static class Ext
{
    public static void Ping(this P p) => Console.WriteLine("ext Ping");
    public static void Deconstruct(this P p, out int a, out int b) { a = 100; b = 200; }
    public static void Add(this P p, int x) => Console.WriteLine("ext Add");
    public static TaskAwaiter<int> GetAwaiter(this P p) => Task.FromResult(100).GetAwaiter();
    public static P Select(this P p, Func<int, int> f) { Console.WriteLine("ext Select"); return p; }
}
class Secret { public static string Who() => "global Secret"; }
class X
{
    static int count = 99;
    public class Y : P { public Y() : base(1L) { } public static void Show() { Console.WriteLine(count + Secret.Who()); } }
}
class Q { }
class Prog
{
    static void Main()
    {
        var p = new P(1);
        p.Ping(); var (a, b) = p; Console.WriteLine(a + b);
        var l = new P(2) { 5 };
        Console.WriteLine(Go(p).Result);
        var r = from x in p select x;
        foreach (var x in p) Console.WriteLine(x);
        Console.WriteLine(P.F(1)); Console.WriteLine(p[0]); p.Run(1);
        dynamic d = p; d.Run(1); 
        X.Y.Show();
        P.A(p); P.B(p); P.C(p); P.D(p); P.E(p); P.Ff(); P.G(); P.H(p); P.I(); P.J(p);
    }
    static async Task<int> Go(P p) => await p;
}
