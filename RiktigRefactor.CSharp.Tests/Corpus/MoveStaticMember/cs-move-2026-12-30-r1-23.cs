// ATTACK x1 B --widen-accessibility
// ATTACK x2 N2.D
// ATTACK x3 N2.D
// ATTACK x4 N1.A
// ATTACK x5 N2.D --widen-accessibility
// ATTACK x6 N1.A
// ATTACK x7 N2.D
// ATTACK x8 N1.A
// ATTACK x9 B
// ATTACK x10 B --widen-accessibility
// ATTACK x11 C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N2.D.F("s")); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); }
  internal new const int /*@x1*/K = 5;
  public new static string /*@x2*/F(int a) => T.L(a, "A.F(int)");
} }
class B : global::N1.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(F(2L)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); }
  public new static int /*@x3*/K => 51;
  internal new static string /*@x4*/F(long a) => T.L(a, "B.F(long)") + B.Prv();
  public new static string /*@x5*/F(double a) => T.L(a, "B.F(double)") + B.Prv() + (T.N++ < 40 ? global::C.H(1.5) : "");
}
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(G((short)4)); }
  public new static string /*@x6*/G(double a) => T.L(a, "C.G(double)") + (T.N++ < 40 ? global::N2.D.H((short)4) : "");
  internal new static string /*@x7*/G(short a) => T.L(a, "C.G(short)") + (T.N++ < 40 ? global::C.G((short)4) : "");
  public new static string /*@x8*/H(double a) => T.L(a, "C.H(double)");
}
namespace N2 { class D : global::N1.A { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.D.F("s")); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::C.H(1.5)); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); }
  internal new static string /*@x9*/H(short a) => T.L(a, "D.H(short)") + (T.N++ < 40 ? K : "");
  public new static string /*@x10*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? F(1) : "");
  public new static string /*@x11*/F(string a) => T.L(a, "D.F(string)");
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
