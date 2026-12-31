// ATTACK x1 N2.B
// ATTACK x2 N2.B --widen-accessibility
// ATTACK x3 N2.D
// ATTACK x4 N2.D --widen-accessibility
// ATTACK x5 N2.D
// ATTACK x6 N2.D
// ATTACK x7 N2.C --widen-accessibility
// ATTACK x8 N2.B
// ATTACK x9 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); }
  public new static string /*@x1*/H(long a) => T.L(a, "A.H(long)") + A.Prv();
  internal new static int /*@x2*/K = 5;
} }
namespace N2 { class B : global::N1.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N1.A.H(2L)); }
  internal new static int /*@x3*/K = 6;
  public new static string /*@x4*/H(long a) => T.L(a, "B.H(long)") + (T.N++ < 40 ? global::N2.C.G((short)4) : "");
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.H(2L)); T.N = 0; Console.WriteLine(global::N2.D.F(1)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(G((short)4)); }
  internal new static string /*@x5*/G(short a) => T.L(a, "C.G(short)") + (T.N++ < 40 ? global::N1.A.K : "");
  public new static int /*@x6*/K = 7;
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.D.F(1)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); }
  public new const int /*@x7*/K = 8;
  internal new static string /*@x8*/F(int a) => T.L(a, "D.F(int)") + (T.N++ < 40 ? global::N1.A.H(2L) : "");
  internal new static string /*@x9*/G(object a) => T.L(a, "D.G(object)");
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
