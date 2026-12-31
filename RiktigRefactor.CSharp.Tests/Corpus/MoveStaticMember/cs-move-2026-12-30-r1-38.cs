// ATTACK x1 N2.D
// ATTACK x2 N2.D
// ATTACK x3 N1.C
// ATTACK x4 N1.C
// ATTACK x5 N2.D --widen-accessibility
// ATTACK x6 N2.D
// ATTACK x7 N2.A
// ATTACK x8 N2.D --widen-accessibility
// ATTACK x9 N2.A
// ATTACK x10 N2.A --widen-accessibility
// ATTACK x11 N1.B
// ATTACK x12 N1.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.K); }
  internal new static string /*@x1*/H(object a) => T.L(a, "A.H(object)") + (T.N++ < 40 ? global::N1.B.F(1.5) : "");
  internal new static string /*@x2*/H(double a) => T.L(a, "A.H(double)");
  public new static string /*@x3*/H(string a) => T.L(a, "A.H(string)");
} }
namespace N1 { class B : global::N2.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N2.A.H((object)3)); }
  public new static string /*@x4*/G(double a) => T.L(a, "B.G(double)");
  public new static string /*@x5*/F(double a) => T.L(a, "B.F(double)") + B.Prv() + (T.N++ < 40 ? global::N1.C.F((short)4) : "");
  internal new static int /*@x6*/K = 6;
  internal new static string /*@x7*/G(int a) => T.L(a, "B.G(int)");
} }
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.F(2L)); T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.F(1.5)); T.N = 0; Console.WriteLine(global::N1.C.F(2L)); }
  public new static string /*@x8*/H(short a) => T.L(a, "C.H(short)");
  internal new static string /*@x9*/F(long a) => T.L(a, "C.F(long)") + (T.N++ < 40 ? global::N1.B.F(1.5) : "");
  public new static int /*@x10*/K = 7;
  public new static string /*@x11*/F(short a) => T.L(a, "C.F(short)") + (T.N++ < 40 ? global::N2.D.K : "");
} }
namespace N2 { class D : global::N2.A { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F(1.5)); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); }
  internal new const int /*@x12*/K = 8;
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
