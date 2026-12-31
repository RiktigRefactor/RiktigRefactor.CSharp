// ATTACK x1 D
// ATTACK x2 D --widen-accessibility
// ATTACK x3 D
// ATTACK x4 D
// ATTACK x5 N1.A --widen-accessibility
// ATTACK x6 N1.A --widen-accessibility
// ATTACK x7 D --widen-accessibility
// ATTACK x8 N1.A --widen-accessibility
// ATTACK x9 N1.B
// ATTACK x10 N1.B
// ATTACK x11 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(G(1.5)); T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::C.H(1.5)); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::C.H(1)); }
  public new static string /*@x1*/G(double a) => T.L(a, "A.G(double)");
  public new static string /*@x2*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? global::D.G(1) : "");
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); T.N = 0; Console.WriteLine(global::C.H(1)); T.N = 0; Console.WriteLine(global::D.G(2L)); T.N = 0; Console.WriteLine(global::D.G(2L)); T.N = 0; Console.WriteLine(K); }
  internal new const int /*@x3*/K = 6;
} }
class C : global::N1.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(H(1.5)); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::C.H(1)); }
  internal new static string /*@x4*/G(object a) => T.L(a, "C.G(object)");
  internal new static string /*@x5*/H(int a) => T.L(a, "C.H(int)") + (T.N++ < 40 ? global::N1.A.G(1.5) : "");
  internal new static string /*@x6*/F(double a) => T.L(a, "C.F(double)");
  public new static string /*@x7*/H(double a) => T.L(a, "C.H(double)");
}
class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(global::C.H(1.5)); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::C.H(1)); T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); }
  public new static string /*@x8*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? global::C.H(1.5) : "");
  public new static string /*@x9*/G(int a) => T.L(a, "D.G(int)") + D.Prv();
  internal new static string /*@x10*/F(long a) => T.L(a, "D.F(long)") + D.Prv();
  public new static int /*@x11*/K => 53;
}
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
