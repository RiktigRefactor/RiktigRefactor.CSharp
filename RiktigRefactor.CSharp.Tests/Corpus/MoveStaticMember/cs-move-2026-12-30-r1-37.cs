// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N2.A
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 N2.D --widen-accessibility
// ATTACK x5 N2.A --widen-accessibility
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 C
// ATTACK x8 N2.B
// ATTACK x9 C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); }
  public new static string /*@x1*/H(string a) => T.L(a, "A.H(string)") + A.Prv() + (T.N++ < 40 ? global::N2.D.K : "");
} }
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::C.F(1)); T.N = 0; Console.WriteLine(global::C.H((object)3)); T.N = 0; Console.WriteLine(global::C.H((object)3)); }
  public new static int /*@x2*/K = 6;
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); }
  public new const int /*@x3*/K = 7;
  public new static string /*@x4*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::C.F(1) : "");
  internal new static string /*@x5*/H(object a) => T.L(a, "C.H(object)") + (T.N++ < 40 ? F(1) : "");
}
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); }
  internal new static string /*@x6*/H(short a) => T.L(a, "D.H(short)") + (T.N++ < 40 ? global::C.K : "");
  internal new static string /*@x7*/F(double a) => T.L(a, "D.F(double)");
  public new static string /*@x8*/G(double a) => T.L(a, "D.G(double)") + D.Prv();
  internal new const int /*@x9*/K = 8;
} }
class M { static void Main() { global::N2.A.Run(); global::N2.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
