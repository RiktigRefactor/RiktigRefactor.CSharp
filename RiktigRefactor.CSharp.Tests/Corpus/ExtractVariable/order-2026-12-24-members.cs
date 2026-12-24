// ATTACK roawait pulled
// ATTACK getawait pulled
// ATTACK leakro pulled
// ATTACK plainro pulled
// ATTACK laterro pulled
// ATTACK virt pulled
// ATTACK autoset pulled
// ATTACK autofix pulled
// ATTACK fieldrun pulled
// ATTACK fieldread pulled
// ATTACK thisfield pulled
// ATTACK compound pulled
// ATTACK thisprop pulled
// ATTACK compprop pulled
// ATTACK prim pulled
// ATTACK staticinit pulled
// ATTACK staticpart pulled
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
static class T
{
    public static string Log = "";
    public static int N(string s) { Log += s; return s.Length; }
    public static void Show(object a, object b) => Console.WriteLine($"{a}|{b}|{Log}");
    public static void Try(Action a) { Log = ""; try { a(); } catch (Exception e) { Console.WriteLine(e.GetType().Name + " " + Log); } }
}
class Early
{
    readonly int _ro;
    public int Get { get; }
    public readonly TaskCompletionSource Gate = new();
    public Task Run;
    public Early()
    {
        Run = Go();
        _ro = 5;
        Get = 6;
        Gate.SetResult();
        Run.Wait();
    }
    async Task<int> Wait() { await Gate.Task; return 1; }
    async Task Go()
    {
        T.Show(_ro, /*[roawait*/await Wait()/*]roawait*/);
        T.Show(Get, 2);
    }
}
class Early2
{
    public int Get { get; }
    readonly TaskCompletionSource _gate = new();
    public Early2()
    {
        var run = Go();
        Get = 6;
        _gate.SetResult();
        run.Wait();
    }
    async Task<int> Wait() { await _gate.Task; return 1; }
    async Task Go()
    {
        T.Show(Get, /*[getawait*/await Wait()/*]getawait*/);
    }
}
ref struct Holder
{
    ref int _r;
    public Holder(ref int r) { _r = ref r; }
    public int Set() { _r++; return _r; }
}
class Leak
{
    readonly int _x = 1;
    readonly int _y = 1;
    public Leak()
    {
        Use(new Holder(ref _x));
        _y = 3;
    }
    void Use(Holder h)
    {
        T.Show(_x, /*[leakro*/h.Set()/*]leakro*/);
        T.Show(_y, /*[plainro*/h.Set()/*]plainro*/);
    }
    public void Later()
    {
        T.Show(_y, /*[laterro*/T.N("later")/*]laterro*/);
    }
}
class Base
{
    public virtual int V { get; } = 1;
    public int Auto { get; set; } = 1;
    public int Fixed { get; } = 9;
    public int Field = 4;
    public int Bump() { Auto++; Field++; return Auto; }
    public void M()
    {
        T.Show(V, /*[virt*/T.N("v")/*]virt*/);
        T.Show(Auto, /*[autoset*/Bump()/*]autoset*/);
        T.Show(Fixed, /*[autofix*/Bump()/*]autofix*/);
        T.Show(Field, /*[fieldrun*/Bump()/*]fieldrun*/);
        T.Show(Field, /*[fieldread*/Auto + 1/*]fieldread*/);
        this.Field = /*[thisfield*/Bump()/*]thisfield*/;
        Console.WriteLine(Field);
        Field += /*[compound*/Bump()/*]compound*/;
        Console.WriteLine(Field);
        this.Auto = /*[thisprop*/Bump() * 2/*]thisprop*/;
        Console.WriteLine(Auto);
        Auto += /*[compprop*/Bump()/*]compprop*/;
        Console.WriteLine(Auto);
    }
}
class Derived : Base { public override int V { get { T.Log += "V" + Auto++; return Auto; } } }
class Prim(int p)
{
    int Up() => ++p;
    public void M()
    {
        T.Show(p, /*[prim*/Up()/*]prim*/);
    }
}
static class S
{
    public static int A = T.N("static-init");
    public static (int X, int Y) Pair;
}
static class S2
{
    public static (int X, int Y) Pair;
    static S2() { T.Log += "cctor"; }
}
static class Program
{
    static void Main()
    {
        new Early();
        new Early2();
        new Leak().Later();
        new Derived().M();
        new Prim(3).M();
        T.Try(StaticField);
        T.Try(StaticPart);
        Console.WriteLine(S2.Pair);
    }
    static void StaticField()
    {
        T.Show(S.A, /*[staticinit*/T.N("e")/*]staticinit*/);
    }
    static void StaticPart()
    {
        S2.Pair.X = /*[staticpart*/T.N("e")/*]staticpart*/;
        Console.WriteLine(T.Log);
    }
}
