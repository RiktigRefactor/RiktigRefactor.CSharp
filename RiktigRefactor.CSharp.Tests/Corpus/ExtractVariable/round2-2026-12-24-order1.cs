// ATTACK rank V
// ATTACK concat V
// ATTACK concat2 V
// ATTACK tupconv V
// ATTACK tparam V
// ATTACK refthis V
// ATTACK refro V
// ATTACK arrstore V
// ATTACK arrstore2 V
// ATTACK compound V
// ATTACK idx V
// ATTACK culture V
// ATTACK nullablerefthis V
using System;
using System.Globalization;
interface IBump { int Bump(); int Value { get; } }
struct Counter : IBump { public int N; public int Bump() { N++; return N * 10; } public int Value => N; }
class Box { public int State; public override string ToString() => "Box" + State; }
class A { public int V; }
class B { public int V; public static int Log; public static implicit operator B(A a) { Log = Program.Global; return new B { V = a.V }; } }
static class Ext
{
    public static int IncRet(ref this int x) { x++; return x * 100; }
    public static int NullIncRet(ref this int? x) { x = x + 1; return 5; }
}
static class Program
{
    public static int Global;
    static int[] arr = new int[3];
    static int idx;
    static int Tick(string s) { Console.WriteLine(s); Global++; return Global; }
    static int TouchBox(Box b) { b.State = 9; return 1; }
    static string SetCulture() { CultureInfo.CurrentCulture = new CultureInfo("de-DE"); return "x"; }
    static void Take((B, int) t, int y) { Console.WriteLine($"Take {t.Item1.V} log={B.Log} {y}"); }
    static void Use<T>(T x, int r) where T : IBump { Console.WriteLine($"Use {x.Value} {r}"); }
    static void Generic<T>(T x) where T : IBump { Use(x, /*[tparam*/x.Bump()/*]tparam*/); }
    static void RefRo(ref readonly int a, int b) { Console.WriteLine($"RefRo {a} {b}"); }
    static int BumpIdx() { idx = 1; return 7; }
    static int SwapArr() { arr = new int[3]; return 8; }
    static void Main()
    {
        var m = new int[/*[idx*/Tick("a")/*]idx*/, Tick("b")];
        var m2 = new int[Tick("a"), /*[rank*/Tick("b")/*]rank*/];
        Console.WriteLine(m.Length + m2.Length);
        var box = new Box();
        string s1 = box + /*[concat*/TouchBox(box).ToString()/*]concat*/;
        Console.WriteLine(s1);
        var box2 = new Box();
        object ob = box2;
        string s2 = ob + /*[concat2*/TouchBox(box2).ToString()/*]concat2*/;
        Console.WriteLine(s2);
        double dd = 1.5;
        string s3 = dd + /*[culture*/SetCulture()/*]culture*/;
        Console.WriteLine(s3);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        (A, int) t = (new A { V = 3 }, 4);
        Global = 100;
        Take(t, /*[tupconv*/Tick("conv")/*]tupconv*/);
        Generic(new Counter());
        int i = 1;
        Console.WriteLine(Math.Max(/*[refthis*/i/*]refthis*/.IncRet(), 0) + " " + i);
        int? ni = 1;
        Console.WriteLine(/*[nullablerefthis*/ni/*]nullablerefthis*/.NullIncRet() + " " + ni);
        int j = 5;
        Func<int> bump = () => 0;
#pragma warning disable CS9192
        RefRo(j, /*[refro*/bump()/*]refro*/);
#pragma warning restore CS9192
        arr[idx] = /*[arrstore*/BumpIdx()/*]arrstore*/;
        Console.WriteLine(string.Join(",", arr));
        var old = arr;
        arr[0] = /*[arrstore2*/SwapArr()/*]arrstore2*/;
        Console.WriteLine(string.Join(",", old) + "|" + string.Join(",", arr));
        idx = 0;
        arr[idx] += /*[compound*/BumpIdx()/*]compound*/;
        Console.WriteLine(string.Join(",", arr));
    }
}
