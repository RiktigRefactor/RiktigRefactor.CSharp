// ATTACK 1 B.T
// ATTACK 2 B.T
// ATTACK 3 B.T
// ATTACK 4 B.T
// ATTACK 5 B.T
// ATTACK 6 B.T
// ATTACK 7 B.T
// ATTACK 8 B.T
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public class Coll { public string Tag = "none"; public List<string> Log = new(); }
public class Coll2 : System.Collections.IEnumerable { public List<string> Log = new(); public System.Collections.IEnumerator GetEnumerator() { yield break; } }
public partial struct Aw : INotifyCompletion { string s; public Aw(string s) { this.s = s; } public bool IsCompleted => true; public string GetResult() => s; public void OnCompleted(Action a) => a(); }
static class Fallback {
    public static IEnumerator<int> GetEnumerator(this object c) { yield return 9; }
    public static void Deconstruct(this object o, out int a, out int b) { a = 9; b = 9; }
    public static void Add(this Coll2 c, long x) => c.Log.Add("Fallback.Add");
    public static Aw GetAwaiter(this object o) => new Aw("Fallback.await");
    public static Coll Select(this object o, Func<int, int> f) { var r = new Coll(); r.Tag = "Fallback.Select"; return r; }
    public static Coll Where(this object o, Func<int, bool> f) { var r = new Coll(); r.Tag = "Fallback.Where"; return r; }
    public static string Named(this object o) => "Fallback.Named";
    public static ref readonly int GetPinnableReference(this object o) => ref Program.Nine;
}
namespace A {
    static class S {
        public static IEnumerator<int> /*@1*/GetEnumerator(this Coll c) { yield return 1; }
        public static void /*@2*/Deconstruct(this Coll o, out int a, out int b) { a = 1; b = 1; }
        public static void /*@3*/Add(this Coll2 c, int x) => c.Log.Add("A.Add");
        public static Aw /*@4*/GetAwaiter(this Coll o) => new Aw("A.await");
        public static Coll /*@5*/Select(this Coll o, Func<int, int> f) { var r = new Coll(); r.Tag = "A.Select"; return r; }
        public static string /*@6*/Named(this Coll o) => "A.Named";
        public static ref readonly int /*@7*/GetPinnableReference(this Coll o) => ref Program.One;
        public static Coll /*@8*/Where(this Coll o, Func<int, bool> f) { var r = new Coll(); r.Tag = "A.Where"; return r; }
    }
}
namespace B { static class T { } }
public partial struct Aw { }
namespace C {
    using A;
    static class Use {
        public static void Run(Coll o) {
            int s = 0; foreach (var x in o) s += x; Console.WriteLine(s);
            var (a, b) = o; Console.WriteLine(a + b);
            var c2 = new Coll2 { 1 }; Console.WriteLine(c2.Log[0]);
            Console.WriteLine(Go(o).Result);
            Console.WriteLine((from x in o select x).Tag);
            Console.WriteLine(o.Named());
            unsafe { fixed (int* p = o) Console.WriteLine(*p); }
            Console.WriteLine((from x in o where x > 0 select x).Tag);
        }
        static async System.Threading.Tasks.Task<string> Go(Coll o) => await o;
    }
}
static class Program { public static int One = 1, Nine = 9; static void Main() { C.Use.Run(new Coll()); } }
