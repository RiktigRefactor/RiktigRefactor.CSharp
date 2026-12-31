// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 C
// ATTACK x3 N1.A
// ATTACK x4 N1.A
// ATTACK x5 N1.B
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 N1.A
// ATTACK x8 N1.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::N1.B.H("s")); }
  public new static int /*@x1*/K = 5;
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::C.H("s")); T.N = 0; Console.WriteLine(global::C.F("s")); }
  internal new static string /*@x2*/H(string a) => T.L(a, "B.H(string)") + B.Prv() + (T.N++ < 40 ? global::N1.A.K : "");
  public new static string /*@x3*/G(long a) => T.L(a, "B.G(long)");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::C.H("s")); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::C.G(1.5)); }
  public new static string /*@x4*/G(double a) => T.L(a, "C.G(double)") + C.Prv();
  internal new static string /*@x5*/H(int a) => T.L(a, "C.H(int)") + C.Prv();
  public new static string /*@x6*/F(string a) => T.L(a, "C.F(string)") + C.Prv();
  internal new static string /*@x7*/H(string a) => T.L(a, "C.H(string)");
}
namespace N2 { class D : global::C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(H(1)); T.N = 0; Console.WriteLine(global::C.F("s")); T.N = 0; Console.WriteLine(global::C.H(1)); }
  public new static string /*@x8*/H(double a) => T.L(a, "D.H(double)");
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
