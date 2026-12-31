// ATTACK x1 N2.D --widen-accessibility
// ATTACK x2 C --widen-accessibility
// ATTACK x3 C
// ATTACK x4 C --widen-accessibility
// ATTACK x5 N2.D
// ATTACK x6 N1.A
// ATTACK x7 B --widen-accessibility
// ATTACK x8 C
// ATTACK x9 N1.A --widen-accessibility
// ATTACK x10 C
// ATTACK x11 N1.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::C.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); }
  public new static int /*@x1*/K => 50;
  internal new static string /*@x2*/G(long a) => T.L(a, "A.G(long)") + A.Prv();
  internal new static string /*@x3*/F(object a) => T.L(a, "A.F(object)");
} }
class B : global::N1.A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(G(2L)); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(G(2L)); }
  public new static int /*@x4*/K => 51;
  internal new static string /*@x5*/G(long a) => T.L(a, "B.G(long)");
}
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(G(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); }
  public new static string /*@x6*/G(double a) => T.L(a, "C.G(double)") + C.Prv() + (T.N++ < 40 ? global::N1.A.K : "");
  internal new static string /*@x7*/G(long a) => T.L(a, "C.G(long)") + (T.N++ < 40 ? G(2L) : "");
}
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::B.K); }
  public new static string /*@x8*/F(short a) => T.L(a, "D.F(short)") + D.Prv();
  internal new static string /*@x9*/G(double a) => T.L(a, "D.G(double)") + (T.N++ < 40 ? global::N2.D.G(1.5) : "");
  internal new static string /*@x10*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? global::N1.A.G(2L) : "");
  public new static string /*@x11*/G(short a) => T.L(a, "D.G(short)");
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
