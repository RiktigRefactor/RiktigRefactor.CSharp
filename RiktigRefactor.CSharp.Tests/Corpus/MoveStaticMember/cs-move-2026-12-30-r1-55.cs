// ATTACK x1 B
// ATTACK x2 B
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 C
// ATTACK x5 C --widen-accessibility
// ATTACK x6 B --widen-accessibility
// ATTACK x7 B
// ATTACK x8 A
// ATTACK x9 A --widen-accessibility
// ATTACK x10 B
// ATTACK x11 B --widen-accessibility
// ATTACK x12 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::C.G("s")); T.N = 0; Console.WriteLine(global::B.F(1.5)); }
  internal new static int /*@x1*/K => 50;
  public new static string /*@x2*/F(short a) => T.L(a, "A.F(short)") + A.Prv() + (T.N++ < 40 ? global::N2.D.K : "");
}
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G("s")); T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::B.F(2L)); T.N = 0; Console.WriteLine(global::A.F((short)4)); }
  internal new static string /*@x3*/F(long a) => T.L(a, "B.F(long)") + (T.N++ < 40 ? global::N2.D.K : "");
  internal new static string /*@x4*/F(double a) => T.L(a, "B.F(double)") + B.Prv() + (T.N++ < 40 ? global::C.K : "");
  public new const int /*@x5*/K = 6;
}
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(G((object)3)); }
  internal new static string /*@x6*/G(int a) => T.L(a, "C.G(int)") + C.Prv();
  internal new const int /*@x7*/K = 7;
  internal new static string /*@x8*/G(string a) => T.L(a, "C.G(string)") + (T.N++ < 40 ? global::N2.D.K : "");
  public new static string /*@x9*/G(object a) => T.L(a, "C.G(object)") + (T.N++ < 40 ? global::C.G((object)3) : "");
}
namespace N2 { class D : global::B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(H(1.5)); T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::C.G((object)3)); }
  public new static string /*@x10*/F(int a) => T.L(a, "D.F(int)") + D.Prv();
  internal new static int /*@x11*/K = 8;
  public new static string /*@x12*/H(double a) => T.L(a, "D.H(double)") + D.Prv() + (T.N++ < 40 ? global::N2.D.K : "");
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
