// ATTACK x1 N1.D
// ATTACK x2 N1.B
// ATTACK x3 N1.B
// ATTACK x4 N1.D --widen-accessibility
// ATTACK x5 N1.B
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N2.C --widen-accessibility
// ATTACK x8 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); T.N = 0; Console.WriteLine(G(2L)); T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); }
  public new static string /*@x1*/H(string a) => T.L(a, "A.H(string)");
  public new static string /*@x2*/G(long a) => T.L(a, "A.G(long)") + A.Prv();
  public new static string /*@x3*/G(string a) => T.L(a, "A.G(string)") + A.Prv();
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); T.N = 0; Console.WriteLine(global::N2.A.G(2L)); T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N2.A.G(2L)); }
  public new static string /*@x4*/F(double a) => T.L(a, "B.F(double)");
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N2.A.G(2L)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); }
  internal new const int /*@x5*/K = 7;
  public new static string /*@x6*/F(short a) => T.L(a, "C.F(short)") + (T.N++ < 40 ? global::N1.B.F(1.5) : "");
} }
namespace N1 { class D : global::N1.B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.G("s")); T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N2.A.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.K); }
  public new static string /*@x7*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? global::N2.A.G(2L) : "");
  internal new static string /*@x8*/G(short a) => T.L(a, "D.G(short)") + D.Prv() + (T.N++ < 40 ? global::N2.A.H("s") : "");
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
