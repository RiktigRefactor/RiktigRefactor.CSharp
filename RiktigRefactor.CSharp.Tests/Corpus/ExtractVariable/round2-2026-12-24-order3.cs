// ATTACK tparamlam V
// ATTACK structlam V
// ATTACK inlarr V
// ATTACK awaitarg V
// ATTACK throwv V
// ATTACK foreachstart V
// ATTACK switchstart V
// ATTACK lockstart V
// ATTACK usingstart V
// ATTACK foreachsub V
// ATTACK switchtuple V
// ATTACK conv V
// ATTACK convnull V
// ATTACK convbox V
// ATTACK convref V
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
interface IBump { int Bump(); int Value { get; } }
struct Counter : IBump { public int N; public int Bump() { N++; return N * 10; } public int Value => N; }
[InlineArray(2)] struct Buf { int e; }
class Res : IDisposable { public string Name; public Res(string n) { Name = n; Console.WriteLine("make " + n); } public void Dispose() => Console.WriteLine("dispose " + Name); }
static class Program
{
    static int g;
    static int Tick(string s) { Console.WriteLine(s); return ++g; }
    static void Use<T>(T x, int r) where T : IBump { Console.WriteLine($"Use {x.Value} {r}"); }
    static int Run(Action a) { a(); return 1; }
    static void Generic<T>(T x) where T : IBump
    {
        Action a = () => x.Bump();
        Use(x, /*[tparamlam*/Run(a)/*]tparamlam*/);
    }
    static void Concrete(Counter x)
    {
        Action a = () => x.Bump();
        Use(x, /*[structlam*/Run(a)/*]structlam*/);
    }
    static int Set(Span<int> s) { s[0] = 42; return 1; }
    static void TakeBuf(Buf b, int r) { Console.WriteLine(b[0] + " " + r); }
    static async Task<int> Later() { await Task.Yield(); return Tick("later"); }
    static async Task Aw() { int loc = Tick("loc"); Console.WriteLine(Math.Max(loc, /*[awaitarg*/await Later()/*]awaitarg*/)); }
    static IEnumerable<int> Items() { Console.WriteLine("items"); yield return 1; }
    static List<int> MakeList() { Console.WriteLine("list"); return new List<int> { 1, 2 }; }
    static object Gate = new object();
    static object GetGate() { Console.WriteLine("gate"); return Gate; }
    static void Print(long l) => Console.WriteLine("long " + l);
    static void Print(int l) => Console.WriteLine("int " + l);
    static void Print(object l) => Console.WriteLine("obj " + l);
    static void Print(int? l) => Console.WriteLine("nint " + l);
    static void Main()
    {
        Generic(new Counter());
        Concrete(new Counter());
        var buf = new Buf();
        Span<int> sp = buf;
        TakeBuf(buf, /*[inlarr*/Set(sp)/*]inlarr*/);
        Aw().Wait();
        try { throw /*[throwv*/new InvalidOperationException("x" + Tick("t"))/*]throwv*/; } catch (Exception e) { Console.WriteLine(e.Message); }
        foreach (var i in /*[foreachstart*/Items()/*]foreachstart*/) Console.WriteLine(i);
        switch (/*[switchstart*/Tick("sw")/*]switchstart*/) { case 1: Console.WriteLine("one"); break; default: Console.WriteLine("other"); break; }
        lock (/*[lockstart*/GetGate()/*]lockstart*/) { Console.WriteLine("locked"); }
        using (/*[usingstart*/new Res("a")/*]usingstart*/) { Console.WriteLine("body"); }
        foreach (var i in /*[foreachsub*/MakeList()/*]foreachsub*/.ToArray()) Console.WriteLine(i);
        switch (Tick("s1"), /*[switchtuple*/Tick("s2")/*]switchtuple*/) { case (_, _): Console.WriteLine("t"); break; }
        int n = Tick("n");
        long wide = /*[conv*/n + 1/*]conv*/;
        Print(wide);
        int? maybe = /*[convnull*/n + 2/*]convnull*/;
        Print(maybe);
        object boxed = /*[convbox*/n + 3/*]convbox*/;
        Print(boxed);
        IEnumerable<int> seq = /*[convref*/MakeList()/*]convref*/;
        Console.WriteLine(seq is List<int>);
    }
}
