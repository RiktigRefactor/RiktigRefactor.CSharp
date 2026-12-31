// ATTACK x1 N1.B
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 N2.D
// ATTACK x4 A
// ATTACK x5 N2.D --widen-accessibility
// ATTACK x6 N1.B
// ATTACK x7 A --widen-accessibility
// ATTACK x8 A
// ATTACK x9 N1.B --widen-accessibility
// ATTACK x10 A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); }
  internal new static string /*@x1*/G(double a) => T.L(a, "A.G(double)");
}
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); T.N = 0; Console.WriteLine(global::A.G(1.5)); }
  public new static string /*@x2*/H(long a) => T.L(a, "B.H(long)");
  internal new static string /*@x3*/F(object a) => T.L(a, "B.F(object)") + B.Prv() + (T.N++ < 40 ? global::N1.B.G(1) : "");
  public new static string /*@x4*/G(int a) => T.L(a, "B.G(int)");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.H(2L)); T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(H((short)4)); }
  internal new static string /*@x5*/H(long a) => T.L(a, "C.H(long)") + (T.N++ < 40 ? global::N1.B.G(1) : "");
  internal new static string /*@x6*/G(object a) => T.L(a, "C.G(object)");
  public new static string /*@x7*/H(short a) => T.L(a, "C.H(short)") + (T.N++ < 40 ? global::N2.D.K : "");
}
namespace N2 { class D : global::N1.B { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::C.G((object)3)); }
  internal new static string /*@x8*/F(double a) => T.L(a, "D.F(double)") + D.Prv() + (T.N++ < 40 ? global::C.G((object)3) : "");
  public new static string /*@x9*/H(short a) => T.L(a, "D.H(short)") + (T.N++ < 40 ? global::C.H((short)4) : "");
  public new const int /*@x10*/K = 8;
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
