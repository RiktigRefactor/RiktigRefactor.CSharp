// ATTACK x1 N2.D --widen-accessibility
// ATTACK x2 N2.D
// ATTACK x3 N1.B
// ATTACK x4 N2.A --widen-accessibility
// ATTACK x5 N1.B --widen-accessibility
// ATTACK x6 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F(1)); T.N = 0; Console.WriteLine(global::N2.D.H(2L)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.C.F(1)); T.N = 0; Console.WriteLine(global::N1.B.K); }
  public new static int /*@x1*/K = 5;
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.B.K); }
  public new const int /*@x2*/K = 6;
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(F(1)); }
  public new static string /*@x3*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::N2.C.F(1) : "");
  public new static string /*@x4*/G(int a) => T.L(a, "C.G(int)") + C.Prv() + (T.N++ < 40 ? global::N1.B.K : "");
} }
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.C.F(1)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.C.F(1)); }
  public new static string /*@x5*/H(long a) => T.L(a, "D.H(long)");
  internal new static int /*@x6*/K => 53;
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
