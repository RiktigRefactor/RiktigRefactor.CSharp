// ATTACK x1 N1.C --widen-accessibility
// ATTACK x2 N1.D --widen-accessibility
// ATTACK x3 N1.B --widen-accessibility
// ATTACK x4 N1.D --widen-accessibility
// ATTACK x5 N1.C
// ATTACK x6 N1.B
// ATTACK x7 N1.A --widen-accessibility
// ATTACK x8 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.G(1.5)); T.N = 0; Console.WriteLine(global::N1.D.K); }
  public new static string /*@x1*/F(short a) => T.L(a, "A.F(short)") + A.Prv();
  public new static string /*@x2*/H(short a) => T.L(a, "A.H(short)") + (T.N++ < 40 ? global::N1.A.F((short)4) : "");
  public new static string /*@x3*/F(long a) => T.L(a, "A.F(long)") + (T.N++ < 40 ? H((short)4) : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F(2L)); T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F(2L)); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.K); }
  internal new static string /*@x4*/H(long a) => T.L(a, "B.H(long)");
  internal new static string /*@x5*/H(double a) => T.L(a, "B.H(double)") + (T.N++ < 40 ? global::N1.D.K : "");
} }
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.F(1.5)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(F(1.5)); }
  internal new static string /*@x6*/F(double a) => T.L(a, "C.F(double)") + (T.N++ < 40 ? global::N1.A.F((short)4) : "");
} }
namespace N1 { class D : global::N1.A { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.A.H((short)4)); T.N = 0; Console.WriteLine(global::N1.B.H(2L)); T.N = 0; Console.WriteLine(global::N1.C.F(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G(1.5)); }
  internal new static string /*@x7*/G(double a) => T.L(a, "D.G(double)");
  public new static int /*@x8*/K => 53;
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
