// ATTACK x1 B
// ATTACK x2 B
// ATTACK x3 B --widen-accessibility
// ATTACK x4 N2.A
// ATTACK x5 N2.A --widen-accessibility
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N2.A --widen-accessibility
// ATTACK x8 N1.C --widen-accessibility
// ATTACK x9 B --widen-accessibility
// ATTACK x10 N2.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(global::N1.C.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.H(1.5)); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); }
  public new static string /*@x1*/F(int a) => T.L(a, "A.F(int)") + (T.N++ < 40 ? global::N1.C.H(1.5) : "");
  public new static string /*@x2*/G(object a) => T.L(a, "A.G(object)");
  internal new static string /*@x3*/F(long a) => T.L(a, "A.F(long)") + A.Prv() + (T.N++ < 40 ? global::N2.D.F((object)3) : "");
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.F(1)); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.A.F(1)); }
  internal new static string /*@x4*/H(long a) => T.L(a, "B.H(long)") + (T.N++ < 40 ? global::N2.D.F((short)4) : "");
}
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.G((object)3)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.A.F(1)); }
  public new static string /*@x5*/G(long a) => T.L(a, "C.G(long)") + C.Prv();
  internal new static string /*@x6*/H(double a) => T.L(a, "C.H(double)") + C.Prv();
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H(2L)); T.N = 0; Console.WriteLine(global::N1.C.H(1.5)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(K); }
  public new static string /*@x7*/F(object a) => T.L(a, "D.F(object)") + D.Prv();
  internal new static string /*@x8*/H(long a) => T.L(a, "D.H(long)") + D.Prv() + (T.N++ < 40 ? global::N1.C.H(1.5) : "");
  internal new static string /*@x9*/F(short a) => T.L(a, "D.F(short)");
  public new static int /*@x10*/K = 8;
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
