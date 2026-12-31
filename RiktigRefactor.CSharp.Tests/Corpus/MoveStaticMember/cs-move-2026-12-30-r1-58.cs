// ATTACK x1 B --widen-accessibility
// ATTACK x2 B --widen-accessibility
// ATTACK x3 C --widen-accessibility
// ATTACK x4 C
// ATTACK x5 C --widen-accessibility
// ATTACK x6 N2.D
// ATTACK x7 N2.A
// ATTACK x8 N2.A --widen-accessibility
// ATTACK x9 B
// ATTACK x10 B --widen-accessibility
// ATTACK x11 N2.A
// ATTACK x12 B
// ATTACK x13 B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.A.H((object)3)); T.N = 0; Console.WriteLine(global::C.H(1)); T.N = 0; Console.WriteLine(global::B.G("s")); T.N = 0; Console.WriteLine(global::N2.A.H((object)3)); }
  public new static string /*@x1*/H(object a) => T.L(a, "A.H(object)") + (T.N++ < 40 ? global::B.G("s") : "");
  internal new static string /*@x2*/H(string a) => T.L(a, "A.H(string)") + (T.N++ < 40 ? global::B.K : "");
  public new static int /*@x3*/K => 50;
  public new static string /*@x4*/F(int a) => T.L(a, "A.F(int)") + (T.N++ < 40 ? global::N2.A.H("s") : "");
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.H((object)3)); T.N = 0; Console.WriteLine(global::C.H(1)); T.N = 0; Console.WriteLine(global::N2.A.H((object)3)); T.N = 0; Console.WriteLine(global::N2.D.F(2L)); T.N = 0; Console.WriteLine(global::B.F(1)); }
  internal new static string /*@x5*/G(string a) => T.L(a, "B.G(string)");
  public new static string /*@x6*/F(string a) => T.L(a, "B.F(string)") + B.Prv() + (T.N++ < 40 ? global::N2.A.H((object)3) : "");
  internal new static int /*@x7*/K = 6;
  internal new static string /*@x8*/F(int a) => T.L(a, "B.F(int)") + (T.N++ < 40 ? global::C.H(1) : "");
}
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.F("s")); T.N = 0; Console.WriteLine(global::N2.A.F(1)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::B.F("s")); }
  public new static string /*@x9*/H(int a) => T.L(a, "C.H(int)");
  public new static string /*@x10*/G(object a) => T.L(a, "C.G(object)") + (T.N++ < 40 ? global::N2.A.F(1) : "");
}
namespace N2 { class D : global::C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(G(1.5)); T.N = 0; Console.WriteLine(global::B.G("s")); T.N = 0; Console.WriteLine(global::N2.A.H("s")); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::B.F("s")); }
  public new static string /*@x11*/G(double a) => T.L(a, "D.G(double)") + (T.N++ < 40 ? global::B.K : "");
  internal new static string /*@x12*/G(short a) => T.L(a, "D.G(short)") + (T.N++ < 40 ? global::N2.D.G((short)4) : "");
  internal new static string /*@x13*/F(long a) => T.L(a, "D.F(long)");
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
