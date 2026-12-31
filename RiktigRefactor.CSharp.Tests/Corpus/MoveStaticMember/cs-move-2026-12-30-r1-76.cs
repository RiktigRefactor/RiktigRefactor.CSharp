// ATTACK x1 N1.B
// ATTACK x2 N1.C --widen-accessibility
// ATTACK x3 N1.C
// ATTACK x4 D
// ATTACK x5 D
// ATTACK x6 D --widen-accessibility
// ATTACK x7 D
// ATTACK x8 N1.B --widen-accessibility
// ATTACK x9 N1.B --widen-accessibility
// ATTACK x10 D
// ATTACK x11 N1.B --widen-accessibility
// ATTACK x12 N1.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G((short)4)); T.N = 0; Console.WriteLine(global::D.F(1)); T.N = 0; Console.WriteLine(global::N1.C.G(1)); T.N = 0; Console.WriteLine(global::N1.C.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.H((object)3)); }
  internal new static string /*@x1*/G(int a) => T.L(a, "A.G(int)");
  internal new static string /*@x2*/H(object a) => T.L(a, "A.H(object)") + A.Prv();
  internal new static string /*@x3*/G(object a) => T.L(a, "A.G(object)");
  public new static string /*@x4*/F(int a) => T.L(a, "A.F(int)") + A.Prv();
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.A.H((object)3)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N1.C.G((short)4)); T.N = 0; Console.WriteLine(global::D.F(1)); }
  public new const int /*@x5*/K = 6;
  internal new static string /*@x6*/H(double a) => T.L(a, "B.H(double)") + B.Prv() + (T.N++ < 40 ? global::N1.C.G((short)4) : "");
  public new static string /*@x7*/F(short a) => T.L(a, "B.F(short)");
} }
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G(1)); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::D.F(1)); T.N = 0; Console.WriteLine(global::N1.C.G(1)); T.N = 0; Console.WriteLine(H((short)4)); }
  public new static string /*@x8*/G(int a) => T.L(a, "C.G(int)");
  public new static string /*@x9*/G(short a) => T.L(a, "C.G(short)");
  public new static string /*@x10*/F(short a) => T.L(a, "C.F(short)");
  internal new static string /*@x11*/H(short a) => T.L(a, "C.H(short)");
} }
class D : global::N1.C { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(global::N1.B.K); }
  public new static string /*@x12*/F(int a) => T.L(a, "D.F(int)") + D.Prv() + (T.N++ < 40 ? global::N1.A.F(1) : "");
}
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
