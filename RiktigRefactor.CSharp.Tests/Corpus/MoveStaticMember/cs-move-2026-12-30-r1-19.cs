// ATTACK x1 N2.C
// ATTACK x2 N2.C
// ATTACK x3 N2.C
// ATTACK x4 N2.A
// ATTACK x5 D --widen-accessibility
// ATTACK x6 B --widen-accessibility
// ATTACK x7 D
// ATTACK x8 N2.A --widen-accessibility
// ATTACK x9 N2.A --widen-accessibility
// ATTACK x10 B
// ATTACK x11 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::B.G(1)); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::B.F(1.5)); }
  public new static string /*@x1*/F(object a) => T.L(a, "A.F(object)");
  internal new static int /*@x2*/K = 5;
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::D.H(1.5)); }
  internal new static string /*@x3*/F(double a) => T.L(a, "B.F(double)") + (T.N++ < 40 ? global::D.G((short)4) : "");
  public new static string /*@x4*/G(int a) => T.L(a, "B.G(int)");
}
namespace N2 { class C : global::B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::D.H(1.5)); }
  public new const int /*@x5*/K = 7;
  internal new static string /*@x6*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::N2.C.K : "");
  public new static string /*@x7*/F(int a) => T.L(a, "C.F(int)");
} }
class D : global::N2.A { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.F(1)); }
  public new static string /*@x8*/H(double a) => T.L(a, "D.H(double)");
  internal new static string /*@x9*/G(short a) => T.L(a, "D.G(short)") + D.Prv() + (T.N++ < 40 ? H(1.5) : "");
  internal new static int /*@x10*/K => 53;
  public new static string /*@x11*/F(long a) => T.L(a, "D.F(long)") + (T.N++ < 40 ? F(2L) : "");
}
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
