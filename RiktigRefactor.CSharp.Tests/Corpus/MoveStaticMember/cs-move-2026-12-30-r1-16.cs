// ATTACK x1 N1.C --widen-accessibility
// ATTACK x2 N1.B --widen-accessibility
// ATTACK x3 N1.A --widen-accessibility
// ATTACK x4 N1.A --widen-accessibility
// ATTACK x5 N1.A
// ATTACK x6 N1.D
// ATTACK x7 N1.A
// ATTACK x8 N1.B
// ATTACK x9 N1.A
// ATTACK x10 N1.B --widen-accessibility
// ATTACK x11 N1.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.G((object)3)); T.N = 0; Console.WriteLine(global::N1.B.H(1)); T.N = 0; Console.WriteLine(global::N1.A.H((object)3)); T.N = 0; Console.WriteLine(global::N1.C.F("s")); }
  public new static string /*@x1*/G(int a) => T.L(a, "A.G(int)") + A.Prv() + (T.N++ < 40 ? H((object)3) : "");
  public new static string /*@x2*/H(object a) => T.L(a, "A.H(object)") + (T.N++ < 40 ? global::N1.B.G((short)4) : "");
} }
namespace N1 { class B : global::N1.A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(H(1)); T.N = 0; Console.WriteLine(global::N1.C.F("s")); T.N = 0; Console.WriteLine(global::N1.C.F("s")); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.F("s")); }
  internal new static string /*@x3*/G(short a) => T.L(a, "B.G(short)");
  public new static string /*@x4*/H(int a) => T.L(a, "B.H(int)") + B.Prv() + (T.N++ < 40 ? global::N1.B.H(1) : "");
  internal new static string /*@x5*/G(double a) => T.L(a, "B.G(double)");
} }
namespace N1 { class C : global::N1.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G((object)3)); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); }
  public new static string /*@x6*/F(long a) => T.L(a, "C.F(long)");
  internal new static string /*@x7*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::N1.D.K : "");
  internal new static int /*@x8*/K => 52;
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.A.H((object)3)); T.N = 0; Console.WriteLine(global::N1.A.H((object)3)); T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(global::N1.C.K); }
  public new static string /*@x9*/G(object a) => T.L(a, "D.G(object)") + D.Prv() + (T.N++ < 40 ? K : "");
  internal new static string /*@x10*/H(object a) => T.L(a, "D.H(object)");
  public new static int /*@x11*/K = 8;
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
