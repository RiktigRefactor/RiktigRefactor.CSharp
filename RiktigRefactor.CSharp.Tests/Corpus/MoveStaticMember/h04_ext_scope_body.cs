// ATTACK 1 B.T
// ATTACK 2 B.T
// ATTACK 3 B.T
// ATTACK 4 B.T
// ATTACK 5 B.T
// ATTACK 6 B.T
// ATTACK 7 B.T
// ATTACK 8 B.T
// ATTACK 9 B.T
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public class Coll { public string Tag = "none"; public List<string> Log = new(); public System.Collections.IEnumerator Dummy() => null!; }
public class Coll2 : System.Collections.IEnumerable { public List<string> Log = new(); public System.Collections.IEnumerator GetEnumerator() { yield break; } }
public struct Aw : INotifyCompletion { string s; public Aw(string s) { this.s = s; } public bool IsCompleted => true; public string GetResult() => s; public void OnCompleted(Action a) => a(); }
namespace A {
    static class X {
        public static IEnumerator<int> GetEnumerator(this Coll c) { yield return 1; }
        public static void Deconstruct(this Coll o, out int a, out int b) { a = 1; b = 1; }
        public static void Add(this Coll2 c, int x) => c.Log.Add("A.Add");
        public static Aw GetAwaiter(this Coll o) => new Aw("A.await");
        public static Coll Select(this Coll o, Func<int, int> f) { var r = new Coll(); r.Tag = "A.Select"; return r; }
        public static string Named(this Coll o) => "A.Named";
        extension(Coll c) { public string Prop => "A.Prop"; public static Coll operator +(Coll a, Coll b) => new Coll { Tag = "A.plus" }; public static string Stat() => "A.Stat"; }
    }
    static class S {
        public static int /*@1*/Sum(Coll o) { int s = 0; foreach (var x in o) s += x; return s; }
        public static int /*@2*/Dec(Coll o) { var (a, b) = o; return a + b; }
        public static string /*@3*/Init() { var o = new Coll2 { 1 }; return o.Log[0]; }
        public static string /*@4*/Await(Coll o) { return Go(o).Result; static async System.Threading.Tasks.Task<string> Go(Coll o) => await o; }
        public static string /*@5*/Qry(Coll o) => (from x in o select x).Tag;
        public static string /*@6*/Nm(Coll o) => o.Named();
        public static string /*@7*/Pr(Coll o) => o.Prop;
        public static string /*@8*/Op(Coll o) => (o + o).Tag;
        public static string /*@9*/St(Coll o) => Coll.Stat();
    }
}
namespace B {
    static class X {
        public static IEnumerator<int> GetEnumerator(this Coll c) { yield return 9; }
        public static void Deconstruct(this Coll o, out int a, out int b) { a = 9; b = 9; }
        public static void Add(this Coll2 c, int x) => c.Log.Add("B.Add");
        public static Aw GetAwaiter(this Coll o) => new Aw("B.await");
        public static Coll Select(this Coll o, Func<int, int> f) { var r = new Coll(); r.Tag = "B.Select"; return r; }
        public static string Named(this Coll o) => "B.Named";
        extension(Coll c) { public string Prop => "B.Prop"; public static Coll operator +(Coll a, Coll b) => new Coll { Tag = "B.plus" }; public static string Stat() => "B.Stat"; }
    }
    static class T { }
}
static class Program { static void Main() { var o = new Coll();
    Console.WriteLine(A.S.Sum(o)); Console.WriteLine(A.S.Dec(o)); Console.WriteLine(A.S.Init()); Console.WriteLine(A.S.Await(o)); Console.WriteLine(A.S.Qry(o));
    Console.WriteLine(A.S.Nm(o)); Console.WriteLine(A.S.Pr(o)); Console.WriteLine(A.S.Op(o)); Console.WriteLine(A.S.St(o)); } }
