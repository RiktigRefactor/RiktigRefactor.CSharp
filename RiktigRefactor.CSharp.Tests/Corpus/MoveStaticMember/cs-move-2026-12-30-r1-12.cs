// ATTACK x1 N2.C --widen-accessibility
// ATTACK x2 N2.D
// ATTACK x3 N2.D
// ATTACK x4 N2.C --widen-accessibility
// ATTACK x5 N2.C --widen-accessibility
// ATTACK x6 N1.A --widen-accessibility
// ATTACK x7 N2.D
// ATTACK x8 N1.A --widen-accessibility
// ATTACK x9 N2.C
// ATTACK x10 N1.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.G(1)); T.N = 0; Console.WriteLine(global::N1.B.H(2L)); T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.G(1)); }
  public new static string /*@x1*/H(short a) => T.L(a, "A.H(short)");
  public new static int /*@x2*/K => 50;
  public new static string /*@x3*/G(double a) => T.L(a, "A.G(double)");
  public new static string /*@x4*/F(short a) => T.L(a, "A.F(short)") + A.Prv() + (T.N++ < 40 ? global::N1.B.K : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.H(2L)); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.H(2L)); }
  internal new const int /*@x5*/K = 6;
  public new static string /*@x6*/H(long a) => T.L(a, "B.H(long)");
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); }
  public new static string /*@x7*/G(int a) => T.L(a, "C.G(int)") + (T.N++ < 40 ? global::N1.A.H((short)4) : "");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); }
  public new const int /*@x8*/K = 8;
  public new static string /*@x9*/F(short a) => T.L(a, "D.F(short)") + (T.N++ < 40 ? global::N1.B.K : "");
  internal new static string /*@x10*/G(int a) => T.L(a, "D.G(int)") + (T.N++ < 40 ? K : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
