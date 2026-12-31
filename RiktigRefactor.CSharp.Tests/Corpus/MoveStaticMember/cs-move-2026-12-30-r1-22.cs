// ATTACK x1 C --widen-accessibility
// ATTACK x2 N2.D
// ATTACK x3 B --widen-accessibility
// ATTACK x4 C
// ATTACK x5 N2.D --widen-accessibility
// ATTACK x6 A
// ATTACK x7 A --widen-accessibility
// ATTACK x8 N2.D
// ATTACK x9 B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::A.H(1)); T.N = 0; Console.WriteLine(global::C.G(2L)); T.N = 0; Console.WriteLine(F(2L)); T.N = 0; Console.WriteLine(global::C.H("s")); }
  public new static string /*@x1*/F(long a) => T.L(a, "A.F(long)");
  internal new static string /*@x2*/H(int a) => T.L(a, "A.H(int)") + (T.N++ < 40 ? global::A.F(2L) : "");
  internal new static string /*@x3*/H(double a) => T.L(a, "A.H(double)") + (T.N++ < 40 ? global::A.H(1.5) : "");
}
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::A.H(1)); T.N = 0; Console.WriteLine(global::B.K); }
  internal new const int /*@x4*/K = 6;
  internal new static string /*@x5*/F(double a) => T.L(a, "B.F(double)") + (T.N++ < 40 ? global::C.G(2L) : "");
}
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::C.G(2L)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(G(2L)); }
  internal new static string /*@x6*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::A.F(2L) : "");
  internal new static string /*@x7*/G(long a) => T.L(a, "C.G(long)") + (T.N++ < 40 ? global::A.H(1.5) : "");
  public new static string /*@x8*/F(double a) => T.L(a, "C.F(double)") + C.Prv() + (T.N++ < 40 ? F(1.5) : "");
}
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G(2L)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::C.H("s")); }
  internal new static string /*@x9*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? global::A.H(1) : "");
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
