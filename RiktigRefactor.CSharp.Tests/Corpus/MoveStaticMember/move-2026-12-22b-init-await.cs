// ATTACK a Q1
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
// ATTACK e Q5
using System;
static class M
{
    public static int n; public static int[] arr = new int[1]; public static S0 s; public static string str = ""; public static CI c = new CI(0);
    public static string? nul = "abc"; public static R r = new R(0);
    public const int K = 3; public static readonly int ro = n;
    public static int Get() => n; public static int Prop => n;
    public static void Mutate() { n = 5; arr[0] = 5; s.v = 5; str = "xxxxx"; c = new CI(5); nul = null; r = new R(5); Log.On = true; }
}
static class Log { public static bool On; public static void Say(string s) { if (On) Console.WriteLine("LATE " + s); else Console.WriteLine("early " + s); } }
struct S0 { public int v; }
struct S { public int v; public S() { v = M.n; Log.Say("S()"); } }
struct S2 { public int v; }
struct S3 { public int v = 4; public S3() { Log.Say("S3()"); } }
record R(int v) { public int snap = M.n; }
class C { public int v = M.n; public int w; }
class CI { public int v; public int at = M.n; public CI(int v) { this.v = v; } public static implicit operator CI(int x) { Log.Say("conv"); return new CI(x); } public static explicit operator int(CI c) => c.v; public static CI operator +(CI a, CI b) { Log.Say("op+"); return new CI(a.v + b.v); } }
static class Cached { public static int v; static Cached() { v = M.n; Log.Say("Cached"); } }
static class G<T> { public static int v = M.n; }
static class Show
{
    public static string Of(object? o) => o switch
    {
        null => "null", int i => i.ToString(), string s => s, int[] a => string.Join(",", a), Func<int> f => "f" + f(), C c => "C" + c.v + c.w, CI ci => "CI" + ci.v + "/" + ci.at,
        Lazy<int> l => "lazy", Type t => t.Name, S s => "S" + s.v, S2 s => "S2" + s.v, S3 s => "S3" + s.v, R r => "R" + r.v + r.snap, System.Collections.Generic.List<int> l => "L" + l.Count,
        byte[] b => "b" + b.Length, FormattableString fs => "fs" + fs.Format, System.Runtime.CompilerServices.ITuple t => "T" + t.Length + Of(t[0]) + Of(t[1]), _ => o.ToString() ?? ""
    };
}

class P1 { public static int /*@a*/x = 1; public static int h = System.Threading.Tasks.Task.FromResult(M.n).Result; }
class Q1 { }
class P2 { public static int /*@b*/x = 1; }
class Q2 { public static int h = System.Threading.Tasks.Task.FromResult(M.n).Result; }
class P3 { public static int /*@c*/x = System.Threading.Tasks.Task.FromResult(M.n).Result; public static int other = 1; }
class Q3 { }
class P4 { public static int /*@d*/x { get; set; } = 1; public static int h { get; } = System.Threading.Tasks.Task.FromResult(M.n).Result; }
class Q4 { }
class P5 { public static int /*@e*/x { get; } = System.Threading.Tasks.Task.FromResult(M.n).Result; public static int other = 1; }
class Q5 { }
class Prog
{
    static void Main()
    {
        Console.WriteLine(P1.x); Console.WriteLine(P2.x); Console.WriteLine(P3.other); Console.WriteLine(P4.x); Console.WriteLine(P5.other);
        M.Mutate();
        Console.WriteLine(Show.Of(P1.h)); Console.WriteLine(Show.Of(Q2.h)); Console.WriteLine(Show.Of(P3.x)); Console.WriteLine(Show.Of(P4.h)); Console.WriteLine(Show.Of(P5.x));
    }
}
