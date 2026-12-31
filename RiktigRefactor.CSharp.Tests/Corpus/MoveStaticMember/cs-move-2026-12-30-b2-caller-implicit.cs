// ATTACK add Q
// ATTACK coll Q
// ATTACK query Q
// ATTACK disp Q
// ATTACK enu Q
// ATTACK han Q
// ATTACK han2 Q
// ATTACK lam Q
// ATTACK loc Q
// ATTACK idx Q
// ATTACK ctor Q
// ATTACK afe Q
// ATTACK pin Q
// ATTACK del Q
// ATTACK newt Q
using System; using System.Collections; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading.Tasks;
class C : IEnumerable { public string S = ""; public void Add(int i, [CallerFilePath] string f = "") => S += System.IO.Path.GetFileName(f); public IEnumerator GetEnumerator() => null!; }
class S1 { public string Select(Func<int,int> f, [CallerFilePath] string p = "") => System.IO.Path.GetFileName(p); }
ref struct D { public void Dispose([CallerFilePath] string p = "") => Console.WriteLine("disp" + System.IO.Path.GetFileName(p)); }
class En { public E1 GetEnumerator() => new(); }
class AEn { public E1 GetAsyncEnumerator([CallerFilePath] string p = "") { Console.WriteLine("aen" + System.IO.Path.GetFileName(p)); return new(); } }
class E1 { public bool MoveNext() => false; public Task<bool> MoveNextAsync() => Task.FromResult(false); public int Current => 1; }
[InterpolatedStringHandler] struct H { public string S = ""; public H(int l, int f, [CallerFilePath] string p = "") { S = System.IO.Path.GetFileName(p); } public void AppendLiteral(string s) { } }
[InterpolatedStringHandler] struct H2 { public string S = ""; public H2(int l, int f) { } public void AppendLiteral(string s, [CallerFilePath] string p = "") { S = System.IO.Path.GetFileName(p); } }
class I { public string this[int i, [CallerFilePath] string p = ""] => System.IO.Path.GetFileName(p); public string N; public I([CallerFilePath] string p = "") { N = System.IO.Path.GetFileName(p); } }
class T { public static string Go<U>(U u) => "x"; }
delegate string Dl([CallerFilePath] string p = "");
class P
{
    public static string /*@add*/A1() => new C { 1 }.S;
    public static string /*@coll*/A2() { C c = [1]; return c.S; }
    public static string /*@query*/A3() => from x in new S1() select x;
    public static string /*@disp*/A4() { using var d = new D(); return ""; }
    public static string /*@enu*/A5() { foreach (var x in new En()) { } return ""; }
    public static string /*@han*/A6() { H h = $"a"; return h.S; }
    public static string /*@han2*/A7() { H2 h = $"a"; return h.S; }
    public static string /*@lam*/A8() { var f = ([CallerFilePath] string p = "") => System.IO.Path.GetFileName(p); return f(); }
    public static string /*@loc*/A9() { return L(); static string L([CallerFilePath] string p = "") => System.IO.Path.GetFileName(p); }
    public static string /*@idx*/B1() => new I()[1];
    public static string /*@ctor*/B2() => new I().N;
    public static async Task<string> /*@afe*/B3() { await foreach (var x in new AEn()) { } return ""; }
    public static string /*@pin*/B4() { I i = new(); return i.N; }
    public static string /*@del*/B5(Dl d) => d();
    public static string /*@newt*/B6() => T.Go(new { a = new I().N });
    static void Main() { foreach (var s in new[] { A1(), A2(), A3(), A4(), A5(), A6(), A7(), A8(), A9(), B1(), B2(), B3().Result, B4(), B5(p => System.IO.Path.GetFileName(p)), B6() }) Console.WriteLine(s); }
}
//// FILE Q.cs
class Q { }
