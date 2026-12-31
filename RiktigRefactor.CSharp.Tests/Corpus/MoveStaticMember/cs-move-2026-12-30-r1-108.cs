// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N2.D
// ATTACK x3 A --widen-accessibility
// ATTACK x4 A
// ATTACK x5 A
// ATTACK x6 C --widen-accessibility
// ATTACK x7 N2.B --widen-accessibility
// ATTACK x8 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(F(2L)); }
  public new static string /*@x1*/H(long a) => T.L(a, "A.H(long)") + A.Prv() + (T.N++ < 40 ? global::N2.D.K : "");
  internal new static string /*@x2*/F(long a) => T.L(a, "A.F(long)") + (T.N++ < 40 ? global::N2.D.H((short)4) : "");
}
namespace N2 { class B : global::A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.K); }
  internal new static int /*@x3*/K => 51;
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::C.K); }
  public new static int /*@x4*/K => 52;
  public new static string /*@x5*/F(short a) => T.L(a, "C.F(short)") + C.Prv();
}
namespace N2 { class D : global::A { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(F(2L)); }
  public new static string /*@x6*/H(short a) => T.L(a, "D.H(short)") + D.Prv();
  internal new static string /*@x7*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? K : "");
  public new const int /*@x8*/K = 8;
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
