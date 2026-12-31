// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 C --widen-accessibility
// ATTACK x3 N2.B --widen-accessibility
// ATTACK x4 C
// ATTACK x5 N1.D
// ATTACK x6 N1.D --widen-accessibility
// ATTACK x7 N1.A
// ATTACK x8 C
// ATTACK x9 N2.B
// ATTACK x10 N2.B
// ATTACK x11 N1.D --widen-accessibility
// ATTACK x12 N2.B
// ATTACK x13 N1.A
// ATTACK x14 N1.A --widen-accessibility
// ATTACK x15 C
// ATTACK x16 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G(1)); T.N = 0; Console.WriteLine(global::N2.B.F("s")); T.N = 0; Console.WriteLine(global::N2.B.H(1.5)); T.N = 0; Console.WriteLine(global::N2.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.D.K); }
  public new static string /*@x1*/H(short a) => T.L(a, "A.H(short)") + A.Prv() + (T.N++ < 40 ? global::N1.D.G(2L) : "");
  internal new static string /*@x2*/F(int a) => T.L(a, "A.F(int)");
  internal new static string /*@x3*/F(long a) => T.L(a, "A.F(long)") + (T.N++ < 40 ? F(2L) : "");
  public new const int /*@x4*/K = 5;
} }
namespace N2 { class B : global::N1.A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.H((object)3)); T.N = 0; Console.WriteLine(global::N2.B.G((object)3)); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::C.H((short)4)); }
  public new static string /*@x5*/G(object a) => T.L(a, "B.G(object)") + B.Prv() + (T.N++ < 40 ? global::N2.B.G((object)3) : "");
  public new static string /*@x6*/H(object a) => T.L(a, "B.H(object)");
  public new static string /*@x7*/H(double a) => T.L(a, "B.H(double)");
  public new static string /*@x8*/F(string a) => T.L(a, "B.F(string)") + (T.N++ < 40 ? K : "");
} }
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N2.B.H((object)3)); }
  internal new static string /*@x9*/H(short a) => T.L(a, "C.H(short)") + (T.N++ < 40 ? global::C.H((short)4) : "");
  public new static string /*@x10*/G(long a) => T.L(a, "C.G(long)");
  internal new static string /*@x11*/H(string a) => T.L(a, "C.H(string)") + C.Prv();
  public new const int /*@x12*/K = 7;
}
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G(1)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N2.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.A.K); }
  public new static string /*@x13*/G(int a) => T.L(a, "D.G(int)") + D.Prv();
  internal new static int /*@x14*/K = 8;
  public new static string /*@x15*/G(long a) => T.L(a, "D.G(long)") + D.Prv();
  public new static string /*@x16*/H(long a) => T.L(a, "D.H(long)") + D.Prv() + (T.N++ < 40 ? K : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
