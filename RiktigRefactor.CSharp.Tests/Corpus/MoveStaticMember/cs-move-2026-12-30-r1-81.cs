// ATTACK x1 N2.D --widen-accessibility
// ATTACK x2 N1.C --widen-accessibility
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 N1.C --widen-accessibility
// ATTACK x5 N2.D
// ATTACK x6 N2.A
// ATTACK x7 N1.B --widen-accessibility
// ATTACK x8 N2.A --widen-accessibility
// ATTACK x9 N1.C
// ATTACK x10 N1.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.H(2L)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.H(2L)); }
  internal new static string /*@x1*/H(object a) => T.L(a, "A.H(object)") + A.Prv() + (T.N++ < 40 ? global::N1.C.K : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); }
  public new static string /*@x2*/G(object a) => T.L(a, "B.G(object)") + B.Prv() + (T.N++ < 40 ? F(2L) : "");
  internal new static string /*@x3*/G(double a) => T.L(a, "B.G(double)") + B.Prv() + (T.N++ < 40 ? G(1.5) : "");
  public new static string /*@x4*/F(long a) => T.L(a, "B.F(long)");
} }
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); }
  internal new static string /*@x5*/G(short a) => T.L(a, "C.G(short)") + (T.N++ < 40 ? global::N2.A.H((object)3) : "");
  internal new static string /*@x6*/H(long a) => T.L(a, "C.H(long)") + (T.N++ < 40 ? global::N2.D.H((object)3) : "");
  internal new static int /*@x7*/K => 52;
} }
namespace N2 { class D : global::N1.C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); }
  internal new static string /*@x8*/G(short a) => T.L(a, "D.G(short)");
  public new static int /*@x9*/K => 53;
  public new static string /*@x10*/H(object a) => T.L(a, "D.H(object)") + D.Prv();
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
