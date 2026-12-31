// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N2.C
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 N2.D --widen-accessibility
// ATTACK x5 N2.A
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N2.D --widen-accessibility
// ATTACK x8 N2.D
// ATTACK x9 N2.B --widen-accessibility
// ATTACK x10 N2.A --widen-accessibility
// ATTACK x11 N2.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.F("s")); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); }
  public new static string /*@x1*/H(string a) => T.L(a, "A.H(string)");
  public new const int /*@x2*/K = 5;
} }
namespace N2 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H(2L)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.C.H(2L)); T.N = 0; Console.WriteLine(global::N2.B.F("s")); T.N = 0; Console.WriteLine(global::N2.C.K); }
  internal new static string /*@x3*/F(object a) => T.L(a, "B.F(object)") + (T.N++ < 40 ? global::N2.B.F(1.5) : "");
  internal new static string /*@x4*/H(string a) => T.L(a, "B.H(string)") + (T.N++ < 40 ? global::N2.B.F("s") : "");
  internal new static string /*@x5*/F(double a) => T.L(a, "B.F(double)") + B.Prv();
  public new static string /*@x6*/F(string a) => T.L(a, "B.F(string)") + (T.N++ < 40 ? global::N2.C.K : "");
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H("s")); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.B.H("s")); }
  internal new static string /*@x7*/G(short a) => T.L(a, "C.G(short)");
  public new static string /*@x8*/H(long a) => T.L(a, "C.H(long)") + (T.N++ < 40 ? global::N2.B.F("s") : "");
  public new const int /*@x9*/K = 7;
} }
namespace N2 { class D : global::N2.C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.B.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.H(2L)); }
  internal new static int /*@x10*/K = 8;
  public new static string /*@x11*/H(string a) => T.L(a, "D.H(string)") + (T.N++ < 40 ? global::N2.B.F((object)3) : "");
} }
class M { static void Main() { global::N2.A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
