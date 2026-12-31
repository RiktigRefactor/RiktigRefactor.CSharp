// ATTACK x1 N1.B
// ATTACK x2 N2.D
// ATTACK x3 N2.C
// ATTACK x4 N1.A --widen-accessibility
// ATTACK x5 N2.C
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 N1.B
// ATTACK x8 N1.A --widen-accessibility
// ATTACK x9 N2.D --widen-accessibility
// ATTACK x10 N1.B --widen-accessibility
// ATTACK x11 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); T.N = 0; Console.WriteLine(K); }
  public new static string /*@x1*/F(double a) => T.L(a, "A.F(double)") + A.Prv();
  internal new static int /*@x2*/K => 50;
  public new static string /*@x3*/F(string a) => T.L(a, "A.F(string)");
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.G(2L)); T.N = 0; Console.WriteLine(global::N1.A.F("s")); }
  public new static string /*@x4*/G(double a) => T.L(a, "B.G(double)");
  public new static string /*@x5*/F(long a) => T.L(a, "B.F(long)") + B.Prv() + (T.N++ < 40 ? global::N1.A.F("s") : "");
} }
namespace N2 { class C : global::N1.A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G((object)3)); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G(2L)); }
  public new static string /*@x6*/G(long a) => T.L(a, "C.G(long)") + C.Prv() + (T.N++ < 40 ? H(1.5) : "");
  public new static string /*@x7*/G(object a) => T.L(a, "C.G(object)") + (T.N++ < 40 ? K : "");
  internal new static string /*@x8*/H(double a) => T.L(a, "C.H(double)") + C.Prv();
  public new static string /*@x9*/G(short a) => T.L(a, "C.G(short)");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.G(2L)); T.N = 0; Console.WriteLine(H((object)3)); T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); }
  internal new static string /*@x10*/H(object a) => T.L(a, "D.H(object)") + D.Prv() + (T.N++ < 40 ? global::N2.C.G((object)3) : "");
  internal new static string /*@x11*/F(object a) => T.L(a, "D.F(object)") + D.Prv() + (T.N++ < 40 ? global::N1.B.F(2L) : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
