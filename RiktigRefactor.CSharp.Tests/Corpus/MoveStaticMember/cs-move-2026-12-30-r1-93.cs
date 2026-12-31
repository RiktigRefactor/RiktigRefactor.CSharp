// ATTACK x1 N2.B
// ATTACK x2 N2.B
// ATTACK x3 N1.D
// ATTACK x4 N2.C
// ATTACK x5 N2.C --widen-accessibility
// ATTACK x6 N2.B
// ATTACK x7 N1.A --widen-accessibility
// ATTACK x8 N1.D
// ATTACK x9 N2.B --widen-accessibility
// ATTACK x10 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); }
  public new static string /*@x1*/F(double a) => T.L(a, "A.F(double)");
  internal new static string /*@x2*/F(short a) => T.L(a, "A.F(short)");
} }
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F(1)); T.N = 0; Console.WriteLine(global::N2.C.G("s")); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); }
  internal new static int /*@x3*/K => 51;
  public new static string /*@x4*/F(short a) => T.L(a, "B.F(short)");
  public new static string /*@x5*/G(long a) => T.L(a, "B.G(long)");
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(G(1.5)); }
  public new static string /*@x6*/G(double a) => T.L(a, "C.G(double)") + (T.N++ < 40 ? global::N1.A.F(1.5) : "");
  public new static string /*@x7*/H(double a) => T.L(a, "C.H(double)") + C.Prv() + (T.N++ < 40 ? global::N2.B.K : "");
  internal new static string /*@x8*/H(object a) => T.L(a, "C.H(object)") + C.Prv() + (T.N++ < 40 ? global::N2.B.G(2L) : "");
  internal new static string /*@x9*/G(string a) => T.L(a, "C.G(string)") + C.Prv() + (T.N++ < 40 ? global::N2.C.H(1.5) : "");
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1)); T.N = 0; Console.WriteLine(global::N2.B.F((short)4)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.G("s")); }
  internal new static string /*@x10*/F(int a) => T.L(a, "D.F(int)");
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
