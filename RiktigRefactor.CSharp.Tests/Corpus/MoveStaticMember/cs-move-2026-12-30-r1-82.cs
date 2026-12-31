// ATTACK x1 N2.C
// ATTACK x2 N2.C
// ATTACK x3 N1.B --widen-accessibility
// ATTACK x4 N2.C
// ATTACK x5 N2.C --widen-accessibility
// ATTACK x6 N1.D
// ATTACK x7 N1.D --widen-accessibility
// ATTACK x8 N1.B --widen-accessibility
// ATTACK x9 N1.D --widen-accessibility
// ATTACK x10 N1.B --widen-accessibility
// ATTACK x11 N2.C --widen-accessibility
// ATTACK x12 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.G(1)); }
  internal new static string /*@x1*/G(int a) => T.L(a, "A.G(int)");
  public new static int /*@x2*/K => 50;
  public new static string /*@x3*/F(long a) => T.L(a, "A.F(long)");
}
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::N1.B.H((object)3)); T.N = 0; Console.WriteLine(global::N2.C.H(1)); }
  internal new static string /*@x4*/G(int a) => T.L(a, "B.G(int)");
  public new static int /*@x5*/K => 51;
  internal new static string /*@x6*/H(object a) => T.L(a, "B.H(object)") + B.Prv();
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::A.G(1)); }
  internal new static string /*@x7*/F(string a) => T.L(a, "C.F(string)");
  internal new static string /*@x8*/G(int a) => T.L(a, "C.G(int)") + C.Prv();
  internal new static string /*@x9*/G(object a) => T.L(a, "C.G(object)") + (T.N++ < 40 ? G((object)3) : "");
  public new static string /*@x10*/H(int a) => T.L(a, "C.H(int)");
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.H(1)); T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); }
  internal new static int /*@x11*/K = 8;
  public new static string /*@x12*/H(short a) => T.L(a, "D.H(short)") + (T.N++ < 40 ? global::N1.D.H((short)4) : "");
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
