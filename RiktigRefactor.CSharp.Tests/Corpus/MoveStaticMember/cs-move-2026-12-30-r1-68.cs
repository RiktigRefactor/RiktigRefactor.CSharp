// ATTACK x1 N2.C --widen-accessibility
// ATTACK x2 N2.D
// ATTACK x3 N2.C
// ATTACK x4 N2.A --widen-accessibility
// ATTACK x5 N2.C
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N1.B
// ATTACK x8 N1.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(1)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); }
  internal new static int /*@x1*/K = 5;
  public new static string /*@x2*/H(string a) => T.L(a, "A.H(string)");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(G(1.5)); }
  public new static string /*@x3*/G(double a) => T.L(a, "B.G(double)") + (T.N++ < 40 ? K : "");
  internal new static string /*@x4*/F(int a) => T.L(a, "B.F(int)") + B.Prv();
  public new static int /*@x5*/K = 6;
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N1.B.F(1)); T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); }
  internal new static string /*@x6*/F(double a) => T.L(a, "C.F(double)") + (T.N++ < 40 ? global::N2.C.F(1.5) : "");
} }
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); }
  internal new static string /*@x7*/G(long a) => T.L(a, "D.G(long)");
  internal new static string /*@x8*/F(double a) => T.L(a, "D.F(double)") + D.Prv();
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
