// ATTACK roawait -
// ATTACK getawait -
// ATTACK leakro -
// ATTACK plainro -
// ATTACK laterro -
// ATTACK virt -
// ATTACK autoset -
// ATTACK autofix -
// ATTACK fieldrun -
// ATTACK fieldread -
// ATTACK thisfield -
// ATTACK compound -
// ATTACK thisprop -
// ATTACK compprop -
// ATTACK prim -
// ATTACK staticinit -
// ATTACK staticpart -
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
        var /*@roawait*/v_roawait = await Wait();
        T.Show(_ro, v_roawait);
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
        var /*@getawait*/v_getawait = await Wait();
        T.Show(Get, v_getawait);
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
        var /*@leakro*/v_leakro = h.Set();
        T.Show(_x, v_leakro);
        var /*@plainro*/v_plainro = h.Set();
        T.Show(_y, v_plainro);
    }
    public void Later()
    {
        var /*@laterro*/v_laterro = T.N("later");
        T.Show(_y, v_laterro);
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
        var /*@virt*/v_virt = T.N("v");
        T.Show(V, v_virt);
        var /*@autoset*/v_autoset = Bump();
        T.Show(Auto, v_autoset);
        var /*@autofix*/v_autofix = Bump();
        T.Show(Fixed, v_autofix);
        var /*@fieldrun*/v_fieldrun = Bump();
        T.Show(Field, v_fieldrun);
        var /*@fieldread*/v_fieldread = Auto + 1;
        T.Show(Field, v_fieldread);
        var /*@thisfield*/v_thisfield = Bump();
        this.Field = v_thisfield;
        Console.WriteLine(Field);
        var /*@compound*/v_compound = Bump();
        Field += v_compound;
        Console.WriteLine(Field);
        var /*@thisprop*/v_thisprop = Bump() * 2;
        this.Auto = v_thisprop;
        Console.WriteLine(Auto);
        var /*@compprop*/v_compprop = Bump();
        Auto += v_compprop;
        Console.WriteLine(Auto);
    }
}
class Derived : Base { public override int V { get { T.Log += "V" + Auto++; return Auto; } } }
class Prim(int p)
{
    int Up() => ++p;
    public void M()
    {
        var /*@prim*/v_prim = Up();
        T.Show(p, v_prim);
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
        var /*@staticinit*/v_staticinit = T.N("e");
        T.Show(S.A, v_staticinit);
    }
    static void StaticPart()
    {
        var /*@staticpart*/v_staticpart = T.N("e");
        S2.Pair.X = v_staticpart;
        Console.WriteLine(T.Log);
    }
}
