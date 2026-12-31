// ATTACK x1 N1.C --widen-accessibility
// ATTACK x2 N1.B
// ATTACK x3 D --widen-accessibility
// ATTACK x4 N1.C --widen-accessibility
// ATTACK x5 A
// ATTACK x6 A --widen-accessibility
// ATTACK x7 A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::D.H(1)); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.K); }
  public new static string /*@x1*/G(short a) => T.L(a, "A.G(short)");
  internal new static int /*@x2*/K = 5;
}
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::A.G((short)4)); }
  internal new static int /*@x3*/K => 51;
  public new static string /*@x4*/H(string a) => T.L(a, "B.H(string)");
  internal new static string /*@x5*/F(object a) => T.L(a, "B.F(object)") + (T.N++ < 40 ? F((object)3) : "");
} }
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.G((short)4)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::D.H(1)); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::A.K); }
  public new const int /*@x6*/K = 7;
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::A.G((short)4)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.C.K); }
  internal new static string /*@x7*/H(int a) => T.L(a, "D.H(int)");
}
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
