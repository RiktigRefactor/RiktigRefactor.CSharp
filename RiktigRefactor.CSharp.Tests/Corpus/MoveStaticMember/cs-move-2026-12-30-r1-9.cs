// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N1.A --widen-accessibility
// ATTACK x3 N2.B --widen-accessibility
// ATTACK x4 N1.A
// ATTACK x5 N1.A
// ATTACK x6 N1.D
// ATTACK x7 N1.A
// ATTACK x8 N1.A --widen-accessibility
// ATTACK x9 N1.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.C.G(1)); }
  internal new static string /*@x1*/H(double a) => T.L(a, "A.H(double)") + A.Prv();
} }
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N1.C.F(2L)); }
  public new static int /*@x2*/K => 51;
} }
namespace N1 { class C : global::N1.A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.G(1)); T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); }
  public new const int /*@x3*/K = 7;
  internal new static string /*@x4*/G(int a) => T.L(a, "C.G(int)");
  public new static string /*@x5*/F(long a) => T.L(a, "C.F(long)") + C.Prv() + (T.N++ < 40 ? global::N2.B.K : "");
  public new static string /*@x6*/F(short a) => T.L(a, "C.F(short)") + (T.N++ < 40 ? global::N2.B.K : "");
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.F(2L)); }
  public new static string /*@x7*/F(object a) => T.L(a, "D.F(object)");
  public new static string /*@x8*/G(short a) => T.L(a, "D.G(short)");
  internal new static int /*@x9*/K = 8;
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
