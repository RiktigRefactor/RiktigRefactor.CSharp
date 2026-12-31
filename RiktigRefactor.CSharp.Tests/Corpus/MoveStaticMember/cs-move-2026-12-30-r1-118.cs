// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 C
// ATTACK x3 N1.D --widen-accessibility
// ATTACK x4 N2.B
// ATTACK x5 N1.D --widen-accessibility
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N2.A --widen-accessibility
// ATTACK x8 N2.B
// ATTACK x9 N2.A --widen-accessibility
// ATTACK x10 C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.F("s")); T.N = 0; Console.WriteLine(global::N1.D.F(2L)); T.N = 0; Console.WriteLine(global::N2.A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.D.F(2L)); T.N = 0; Console.WriteLine(global::N2.A.G(1.5)); }
  internal new static string /*@x1*/H(double a) => T.L(a, "A.H(double)") + A.Prv() + (T.N++ < 40 ? global::N2.B.F(1.5) : "");
  public new static string /*@x2*/G(double a) => T.L(a, "A.G(double)") + A.Prv() + (T.N++ < 40 ? global::C.F("s") : "");
  public new static string /*@x3*/F(long a) => T.L(a, "A.F(long)") + (T.N++ < 40 ? global::C.K : "");
  public new static string /*@x4*/G(string a) => T.L(a, "A.G(string)") + (T.N++ < 40 ? global::N2.A.G(1.5) : "");
} }
namespace N2 { class B : global::N2.A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.F(1.5)); T.N = 0; Console.WriteLine(global::N2.A.G(1.5)); T.N = 0; Console.WriteLine(H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.F(2L)); T.N = 0; Console.WriteLine(global::C.F("s")); }
  public new static string /*@x5*/F(double a) => T.L(a, "B.F(double)") + (T.N++ < 40 ? global::N2.B.H((object)3) : "");
  public new static string /*@x6*/H(object a) => T.L(a, "B.H(object)") + B.Prv() + (T.N++ < 40 ? global::N2.B.F(1.5) : "");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(G((object)3)); T.N = 0; Console.WriteLine(global::N2.B.H((object)3)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N2.B.F(1.5)); T.N = 0; Console.WriteLine(F("s")); }
  public new static int /*@x7*/K = 7;
  internal new static string /*@x8*/G(object a) => T.L(a, "C.G(object)") + C.Prv() + (T.N++ < 40 ? global::C.K : "");
  internal new static string /*@x9*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::C.K : "");
}
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.F(2L)); T.N = 0; Console.WriteLine(global::N2.B.F(1.5)); T.N = 0; Console.WriteLine(global::C.F("s")); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.G(1.5)); }
  internal new static string /*@x10*/F(long a) => T.L(a, "D.F(long)") + (T.N++ < 40 ? global::N2.A.G(1.5) : "");
} }
class M { static void Main() { global::N2.A.Run(); global::N2.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
