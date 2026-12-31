// ATTACK x1 N1.D
// ATTACK x2 N1.D --widen-accessibility
// ATTACK x3 N1.D
// ATTACK x4 B
// ATTACK x5 N2.A --widen-accessibility
// ATTACK x6 N1.D --widen-accessibility
// ATTACK x7 N2.A
// ATTACK x8 N1.D --widen-accessibility
// ATTACK x9 B --widen-accessibility
// ATTACK x10 N2.A
// ATTACK x11 N2.A --widen-accessibility
// ATTACK x12 B
// ATTACK x13 N2.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::C.H(1)); T.N = 0; Console.WriteLine(global::N1.D.F(1.5)); }
  public new static string /*@x1*/H(double a) => T.L(a, "A.H(double)") + (T.N++ < 40 ? H(1.5) : "");
  public new static string /*@x2*/F(string a) => T.L(a, "A.F(string)") + A.Prv();
  internal new static string /*@x3*/F(short a) => T.L(a, "A.F(short)");
  public new static int /*@x4*/K = 5;
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.F(1.5)); T.N = 0; Console.WriteLine(global::C.H("s")); T.N = 0; Console.WriteLine(global::B.G((short)4)); }
  public new static string /*@x5*/G(short a) => T.L(a, "B.G(short)") + B.Prv() + (T.N++ < 40 ? global::N1.D.F((object)3) : "");
  public new static string /*@x6*/F(string a) => T.L(a, "B.F(string)");
  internal new const int /*@x7*/K = 6;
}
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(global::B.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.F(1.5)); T.N = 0; Console.WriteLine(H("s")); }
  public new static string /*@x8*/G(int a) => T.L(a, "C.G(int)") + C.Prv();
  public new static string /*@x9*/H(string a) => T.L(a, "C.H(string)");
  public new static string /*@x10*/H(int a) => T.L(a, "C.H(int)");
}
namespace N1 { class D : global::B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::C.H(1)); T.N = 0; Console.WriteLine(global::B.F("s")); }
  internal new static int /*@x11*/K = 8;
  public new static string /*@x12*/F(double a) => T.L(a, "D.F(double)") + (T.N++ < 40 ? global::N2.A.F((short)4) : "");
  public new static string /*@x13*/F(object a) => T.L(a, "D.F(object)") + D.Prv() + (T.N++ < 40 ? global::N2.A.H(1.5) : "");
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
