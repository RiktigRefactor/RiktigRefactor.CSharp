// ATTACK x1 N2.C
// ATTACK x2 N2.D
// ATTACK x3 N2.D
// ATTACK x4 N2.B --widen-accessibility
// ATTACK x5 N2.B
// ATTACK x6 N2.D --widen-accessibility
// ATTACK x7 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N2.B.H((short)4)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); }
  internal new static string /*@x1*/F(int a) => T.L(a, "A.F(int)") + (T.N++ < 40 ? global::N2.B.H((short)4) : "");
} }
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(global::N2.C.H(1)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.C.H(1)); T.N = 0; Console.WriteLine(H((short)4)); }
  public new static string /*@x2*/H(short a) => T.L(a, "B.H(short)");
  internal new static int /*@x3*/K = 6;
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); }
  internal new static string /*@x4*/H(int a) => T.L(a, "C.H(int)") + (T.N++ < 40 ? global::N2.C.H(1) : "");
  internal new static string /*@x5*/H(object a) => T.L(a, "C.H(object)") + C.Prv() + (T.N++ < 40 ? global::N2.D.F((object)3) : "");
  internal new static string /*@x6*/G(int a) => T.L(a, "C.G(int)") + (T.N++ < 40 ? global::N1.A.F(1) : "");
} }
namespace N2 { class D : global::N1.A { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N2.C.H(1)); }
  public new static string /*@x7*/F(object a) => T.L(a, "D.F(object)") + (T.N++ < 40 ? global::N2.C.G(1) : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
