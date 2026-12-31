// ATTACK x1 N1.D
// ATTACK x2 C
// ATTACK x3 N1.D --widen-accessibility
// ATTACK x4 N1.D
// ATTACK x5 C
// ATTACK x6 N1.D
// ATTACK x7 N2.A --widen-accessibility
// ATTACK x8 N2.A --widen-accessibility
// ATTACK x9 N2.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F(1)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N1.D.G(2L)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); }
  internal new static string /*@x1*/H(double a) => T.L(a, "A.H(double)");
  public new static int /*@x2*/K => 50;
} }
namespace N1 { class B : global::N2.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N1.D.G(2L)); T.N = 0; Console.WriteLine(F(2L)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(G(2L)); }
  public new static string /*@x3*/G(long a) => T.L(a, "B.G(long)") + (T.N++ < 40 ? global::N1.D.K : "");
  public new static int /*@x4*/K => 51;
  internal new static string /*@x5*/F(long a) => T.L(a, "B.F(long)") + (T.N++ < 40 ? global::N1.D.G(2L) : "");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F(1)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G(2L)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.B.K); }
  public new static int /*@x6*/K => 52;
}
namespace N1 { class D : global::N1.B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.D.G(2L)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::C.K); }
  public new static string /*@x7*/F(int a) => T.L(a, "D.F(int)");
  internal new static string /*@x8*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? global::C.K : "");
  internal new static int /*@x9*/K = 8;
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
