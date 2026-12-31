// ATTACK x1 N2.C
// ATTACK x2 N2.C
// ATTACK x3 N2.C
// ATTACK x4 N2.C
// ATTACK x5 N2.D
// ATTACK x6 N2.C --widen-accessibility
// ATTACK x7 N2.C --widen-accessibility
// ATTACK x8 A
// ATTACK x9 N2.C --widen-accessibility
// ATTACK x10 N2.B --widen-accessibility
// ATTACK x11 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N2.D.F(1)); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); }
  public new static string /*@x1*/H(string a) => T.L(a, "A.H(string)") + (T.N++ < 40 ? global::A.K : "");
  internal new const int /*@x2*/K = 5;
  internal new static string /*@x3*/H(long a) => T.L(a, "A.H(long)") + (T.N++ < 40 ? global::A.K : "");
  public new static string /*@x4*/H(object a) => T.L(a, "A.H(object)");
}
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H(2L)); T.N = 0; Console.WriteLine(global::A.H(2L)); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); }
  internal new static string /*@x5*/H(short a) => T.L(a, "B.H(short)");
  internal new static string /*@x6*/G(long a) => T.L(a, "B.G(long)");
  internal new static string /*@x7*/H(long a) => T.L(a, "B.H(long)");
} }
namespace N2 { class C : global::N2.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H(2L)); T.N = 0; Console.WriteLine(global::N2.B.H(2L)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::A.H((object)3)); }
  internal new static string /*@x8*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::N2.B.H(2L) : "");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.H(2L)); T.N = 0; Console.WriteLine(global::N2.C.F(1)); T.N = 0; Console.WriteLine(global::N2.B.H(2L)); T.N = 0; Console.WriteLine(global::N2.B.H((short)4)); T.N = 0; Console.WriteLine(global::N2.B.H(2L)); }
  internal new static string /*@x9*/F(int a) => T.L(a, "D.F(int)") + (T.N++ < 40 ? global::N2.D.K : "");
  public new static string /*@x10*/H(long a) => T.L(a, "D.H(long)") + D.Prv() + (T.N++ < 40 ? global::A.H("s") : "");
  internal new static int /*@x11*/K => 53;
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
