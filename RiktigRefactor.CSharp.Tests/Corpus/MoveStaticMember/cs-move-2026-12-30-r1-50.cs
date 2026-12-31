// ATTACK x1 N1.C --widen-accessibility
// ATTACK x2 N1.C
// ATTACK x3 N2.D
// ATTACK x4 N1.C
// ATTACK x5 N2.D
// ATTACK x6 N1.C
// ATTACK x7 N2.D --widen-accessibility
// ATTACK x8 N1.B
// ATTACK x9 N1.A --widen-accessibility
// ATTACK x10 N1.C --widen-accessibility
// ATTACK x11 N1.A
// ATTACK x12 N1.B
// ATTACK x13 N1.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.H(2L)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); }
  public new static string /*@x1*/F(double a) => T.L(a, "A.F(double)") + A.Prv();
  internal new static string /*@x2*/H(long a) => T.L(a, "A.H(long)");
  internal new static string /*@x3*/F(long a) => T.L(a, "A.F(long)") + (T.N++ < 40 ? global::N1.B.G(1) : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.H(2L)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.B.H(2L)); }
  internal new static string /*@x4*/F(object a) => T.L(a, "B.F(object)");
  public new static string /*@x5*/H(long a) => T.L(a, "B.H(long)") + B.Prv() + (T.N++ < 40 ? global::N1.C.K : "");
  public new static string /*@x6*/G(int a) => T.L(a, "B.G(int)") + B.Prv() + (T.N++ < 40 ? global::N1.B.H(2L) : "");
} }
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.D.G("s")); T.N = 0; Console.WriteLine(global::N2.D.F(2L)); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); }
  internal new const int /*@x7*/K = 7;
  internal new static string /*@x8*/F(short a) => T.L(a, "C.F(short)") + C.Prv();
  public new static string /*@x9*/H(short a) => T.L(a, "C.H(short)");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(G("s")); T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); }
  public new static string /*@x10*/F(long a) => T.L(a, "D.F(long)");
  public new static string /*@x11*/H(object a) => T.L(a, "D.H(object)") + D.Prv() + (T.N++ < 40 ? global::N1.B.H(2L) : "");
  public new const int /*@x12*/K = 8;
  public new static string /*@x13*/G(string a) => T.L(a, "D.G(string)") + (T.N++ < 40 ? F(2L) : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
