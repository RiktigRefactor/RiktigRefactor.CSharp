// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 T
// ATTACK 8 T
// ATTACK 9 T
// ATTACK 10 T
// ATTACK 11 T
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
class Outer : IEnumerable<int> {
    public Outer() { } private Outer(int x) { Tag = "private-int"; } public Outer(long x) { Tag = "public-long"; }
    public string Tag = "none"; public List<string> Log = new();
    private IEnumerator<int> GetEnumerator() { yield return 1; }
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 9; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 9; }
    private void Deconstruct(out int a, out int b) { a = 1; b = 1; }
    private void Add(int x) => Log.Add("private-Add"); public void Add(long x) => Log.Add("public-Add");
    private string this[int i] => "private-idx"; public string this[long i] => "public-idx";
    private int Length => 1; public int Count => 2;
    private string this[Index i] => "private-Index"; public string this[short i] => "public-short:" + i;
    private TaskAwaiterLike GetAwaiter() => new TaskAwaiterLike("private-await");
    private Outer Select(Func<int, int> f) { var o = new Outer(); o.Tag = "private-Select"; return o; }
    public struct TaskAwaiterLike : INotifyCompletion { string s; public TaskAwaiterLike(string s) { this.s = s; } public bool IsCompleted => true; public string GetResult() => s; public void OnCompleted(Action a) => a(); }
    public static int /*@1*/Sum(Outer o) { int s = 0; foreach (var x in o) s += x; return s; }
    public static int /*@2*/Dec(Outer o) { var (a, b) = o; return a + b; }
    public static string /*@3*/Init() { var o = new Outer { 1 }; return o.Log[0]; }
    public static string /*@4*/Ctor() => new Outer(1).Tag;
    public static string /*@5*/Idx(Outer o) => o[1];
    public static string /*@6*/Pat(Outer o) => o is [..] ? "list" : "no";
    public static string /*@7*/Hat(Outer o) => o[^1];
    public static string /*@8*/Aw(Outer o) { return Go(o).Result; static async System.Threading.Tasks.Task<string> Go(Outer o) => await o; }
    public static string /*@9*/Qry(Outer o) => (from x in o select x).Tag;
    public static string /*@10*/Ctor2() { Outer o = new(1); return o.Tag; }
    public static class In { public static int /*@11*/Sum2(Outer o) { int s = 0; foreach (var x in o) s += x; return s; } }
}
static class Ext {
    public static void Deconstruct(this Outer o, out int a, out int b) { a = 9; b = 9; }
    public static Outer.TaskAwaiterLike GetAwaiter(this Outer o) => new Outer.TaskAwaiterLike("ext-await");
    public static Outer Select(this Outer o, Func<int, int> f) { var r = new Outer(); r.Tag = "ext-Select"; return r; }
}
static class T { }
static class Program { static void Main() { var o = new Outer();
    Console.WriteLine(Outer.Sum(o)); Console.WriteLine(Outer.Dec(o)); Console.WriteLine(Outer.Init()); Console.WriteLine(Outer.Ctor()); Console.WriteLine(Outer.Idx(o));
    Console.WriteLine(Outer.Pat(o)); Console.WriteLine(Outer.Hat(o)); Console.WriteLine(Outer.Aw(o)); Console.WriteLine(Outer.Qry(o)); Console.WriteLine(Outer.Ctor2()); Console.WriteLine(Outer.In.Sum2(o)); } }
