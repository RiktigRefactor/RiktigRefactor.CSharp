// ATTACK x1 N1.D
// ATTACK x2 N1.C --widen-accessibility
// ATTACK x3 N1.A --widen-accessibility
// ATTACK x4 N1.A
// ATTACK x5 N1.A
// ATTACK x6 N2.B --widen-accessibility
// ATTACK x7 N1.A
// ATTACK x8 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.G(1.5)); T.N = 0; Console.WriteLine(global::N1.C.F(1.5)); }
  internal new static string /*@x1*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::N1.C.K : "");
  public new static string /*@x2*/H(long a) => T.L(a, "A.H(long)") + (T.N++ < 40 ? global::N1.A.H(2L) : "");
} }
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.H(2L)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.B.F(1.5)); T.N = 0; Console.WriteLine(global::N2.B.F(1.5)); }
  public new static string /*@x3*/F(double a) => T.L(a, "B.F(double)") + (T.N++ < 40 ? global::N1.C.G(1.5) : "");
} }
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.F(1.5)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.F(1)); }
  public new static int /*@x4*/K => 52;
  internal new static string /*@x5*/G(double a) => T.L(a, "C.G(double)") + (T.N++ < 40 ? global::N1.C.K : "");
  public new static string /*@x6*/F(double a) => T.L(a, "C.F(double)") + C.Prv() + (T.N++ < 40 ? global::N1.A.H(2L) : "");
  public new static string /*@x7*/F(int a) => T.L(a, "C.F(int)");
} }
namespace N1 { class D : global::N1.C { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1)); T.N = 0; Console.WriteLine(global::N1.A.F("s")); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.F(1)); T.N = 0; Console.WriteLine(global::N1.D.G(2L)); }
  public new static string /*@x8*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? F(1) : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
