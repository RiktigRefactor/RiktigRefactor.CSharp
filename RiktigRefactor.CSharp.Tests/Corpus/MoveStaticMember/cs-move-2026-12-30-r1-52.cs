// ATTACK x1 B --widen-accessibility
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 N2.C --widen-accessibility
// ATTACK x4 N1.A
// ATTACK x5 N1.A
// ATTACK x6 N2.D --widen-accessibility
// ATTACK x7 N2.D --widen-accessibility
// ATTACK x8 N1.A
// ATTACK x9 N2.C
// ATTACK x10 N2.C
// ATTACK x11 N1.A
// ATTACK x12 B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G((short)4)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); }
  public new static string /*@x1*/H(string a) => T.L(a, "A.H(string)");
  public new static string /*@x2*/F(int a) => T.L(a, "A.F(int)") + A.Prv();
} }
class B : global::N1.A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::B.G("s")); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.C.F(1)); }
  public new const int /*@x3*/K = 6;
  public new static string /*@x4*/F(long a) => T.L(a, "B.F(long)") + (T.N++ < 40 ? global::B.F(2L) : "");
  public new static string /*@x5*/G(string a) => T.L(a, "B.G(string)");
  public new static string /*@x6*/G(short a) => T.L(a, "B.G(short)") + B.Prv();
}
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); }
  public new static int /*@x7*/K = 7;
  public new static string /*@x8*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::N1.A.F(1) : "");
} }
namespace N2 { class D : global::N2.C { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(G(2L)); T.N = 0; Console.WriteLine(global::B.G("s")); T.N = 0; Console.WriteLine(global::N1.A.H("s")); T.N = 0; Console.WriteLine(global::B.F(2L)); T.N = 0; Console.WriteLine(F(1)); }
  public new static string /*@x9*/H(double a) => T.L(a, "D.H(double)");
  public new static string /*@x10*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? global::B.K : "");
  public new static int /*@x11*/K => 53;
  internal new static string /*@x12*/G(object a) => T.L(a, "D.G(object)") + (T.N++ < 40 ? global::B.G("s") : "");
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
