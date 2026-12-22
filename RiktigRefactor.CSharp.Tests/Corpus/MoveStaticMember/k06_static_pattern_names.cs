// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 R
// ATTACK 7 T
// ATTACK 8 T
// ATTACK 9 T
// ATTACK 10 T
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public struct Aw : INotifyCompletion { string s; public Aw(string s) { this.s = s; } public bool IsCompleted => true; public string GetResult() => s; public void OnCompleted(Action a) => a(); }
static class S {
    public static int /*@1*/Length => 100;
    public static IEnumerator<int> /*@2*/GetEnumerator() { yield return 100; }
    public static void /*@3*/Deconstruct(out int a, out int b) { a = 100; b = 100; }
    public static Aw /*@4*/GetAwaiter() => new Aw("static-await");
    public static void /*@5*/Add(int x) { Console.WriteLine("static Add"); }
    public static void /*@6*/Dispose() { Console.WriteLine("static Dispose"); }
    public static T /*@7*/Select(Func<int, int> f) => new T { Tag = "static-Select" };
    public static ref readonly int /*@8*/GetPinnableReference() => ref Program.Hundred;
    public static int /*@9*/Count => 100;
    public static T /*@10*/Slice(int a, int b) => new T { Tag = "static-Slice" };
}
class T : IEnumerable<int> {
    public string Tag = "none"; public List<string> Log = new();
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 1; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 1; }
    public string this[int i] => "idx" + i;
    public string this[Range r] => "range";
}
class TC : T { public int Count => 5; }
ref struct R : IDisposable { void IDisposable.Dispose() { Console.WriteLine("iface Dispose"); } }
static class Ext {
    public static void Deconstruct(this T o, out int a, out int b) { a = 1; b = 1; }
    public static Aw GetAwaiter(this T o) => new Aw("ext-await");
    public static void Add(this T o, int x) => o.Log.Add("ext-Add");
    public static T Select(this T o, Func<int, int> f) => new T { Tag = "ext-Select" };
    public static ref readonly int GetPinnableReference(this T o) => ref Program.One;
}
static class Program { public static int One = 1, Hundred = 100;
    static async System.Threading.Tasks.Task<string> Go(T o) => await o;
    static void Main() { var o = new TC();
    Console.WriteLine(o[^1]); foreach (var x in o) Console.WriteLine(x); var (a, b) = o; Console.WriteLine(a + b); Console.WriteLine(Go(o).Result);
    var c = new T { 1 }; Console.WriteLine(c.Log[0]); using (var r = new R()) { } Console.WriteLine((from x in o select x).Tag);
    unsafe { fixed (int* p = o) Console.WriteLine(*p); } Console.WriteLine(o is [..] ? "lp" : "nolp"); Console.WriteLine(o[1..]);
    Console.WriteLine(S.Length + S.Count); S.Add(1); S.Dispose(); } }
