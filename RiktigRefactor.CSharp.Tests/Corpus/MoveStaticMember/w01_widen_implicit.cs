// ATTACK 1 T --widen-accessibility
// ATTACK 2 T --widen-accessibility
// ATTACK 3 T --widen-accessibility
// ATTACK 4 T --widen-accessibility
// ATTACK 5 T --widen-accessibility
// ATTACK 6 T --widen-accessibility
// ATTACK 7 T --widen-accessibility
// ATTACK 8 T --widen-accessibility
// ATTACK 9 T --widen-accessibility
// ATTACK 10 T --widen-accessibility
// ATTACK 11 T --widen-accessibility
// ATTACK 12 T --widen-accessibility
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public struct Aw : INotifyCompletion { string s; public Aw(string s) { this.s = s; } public bool IsCompleted => true; public string GetResult() => s; public void OnCompleted(Action a) => a(); }
class Outer : IEnumerable<int> {
    public Outer() { } private Outer(int x) { Tag = "private-int"; } public Outer(long x) { Tag = "public-long"; }
    public string Tag = "none"; public List<string> Log = new();
    private IEnumerator<int> GetEnumerator() { yield return 1; }
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 9; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 9; }
    private void Deconstruct(out int a, out int b) { a = 1; b = 1; }
    private void Add(int x) => Log.Add("private-Add"); public void Add(long x) => Log.Add("public-Add");
    private string this[int i] => "private-idx"; public string this[long i] => "public-idx";
    private int Length => 1; public int Count => 2; public string this[short i] => "short:" + i;
    private Aw GetAwaiter() => new Aw("private-await");
    private Outer Select(Func<int, int> f) { var o = new Outer(); o.Tag = "private-Select"; return o; }
    private static string Ov(int x) => "private-Ov"; public static string Ov(long x) => "public-Ov";
    private static string Dy(int x) => "private-Dy"; public static string Dy(object x) => "public-Dy";
    private class Hid { public override string ToString() => "private-Hid"; }
    private static int Cnt;
    public static int /*@1*/UseEnum(Outer o) { var e = o.GetEnumerator(); e.MoveNext(); return e.Current; }
    public static int /*@2*/UseDec(Outer o) { o.Deconstruct(out var a, out var b); return a + b; }
    public static string /*@3*/UseAdd() { var o = new Outer(); o.Add(1); return o.Log[0]; }
    public static string /*@4*/UseCtor() => new Outer(1).Tag;
    public static string /*@5*/UseIdx(Outer o) => o[1];
    public static int /*@6*/UseLen(Outer o) => o.Length;
    public static string /*@7*/UseAw(Outer o) => o.GetAwaiter().GetResult();
    public static string /*@8*/UseSel(Outer o) => o.Select(x => x).Tag;
    public static string /*@9*/UseOv() => Ov(1);
    public static string /*@10*/UseDy() => Dy(1);
    public static string /*@11*/UseHid() => new Hid().ToString();
    public static int /*@12*/UseCnt() => ++Cnt;
}
static class Ext {
    public static void Deconstruct(this Outer o, out int a, out int b) { a = 9; b = 9; }
    public static Aw GetAwaiter(this Outer o) => new Aw("ext-await");
    public static Outer Select(this Outer o, Func<int, int> f) { var r = new Outer(); r.Tag = "ext-Select"; return r; }
}
static class T { }
static class Program {
    static async System.Threading.Tasks.Task<string> Go(Outer o) => await o;
    static void Main() { var o = new Outer();
    Console.WriteLine(Outer.UseEnum(o) + Outer.UseDec(o) + Outer.UseAdd() + Outer.UseCtor() + Outer.UseIdx(o) + Outer.UseLen(o) + Outer.UseAw(o) + Outer.UseSel(o) + Outer.UseOv() + Outer.UseDy() + Outer.UseHid() + Outer.UseCnt());
    int s = 0; foreach (var x in o) s += x; Console.WriteLine(s);
    var (a, b) = o; Console.WriteLine(a + b);
    var c = new Outer { 1 }; Console.WriteLine(c.Log[0]);
    Console.WriteLine(new Outer(1).Tag); Outer n = new(1); Console.WriteLine(n.Tag);
    Console.WriteLine(o[1]);
    Console.WriteLine(Go(o).Result); Console.WriteLine((from x in o select x).Tag);
    Console.WriteLine(Outer.Ov(1)); dynamic d = 1; Console.WriteLine(Outer.Dy(d)); } }
