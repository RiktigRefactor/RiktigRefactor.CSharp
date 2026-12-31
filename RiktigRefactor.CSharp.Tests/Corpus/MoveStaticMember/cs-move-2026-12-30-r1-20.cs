// ATTACK x1 N2.B
// ATTACK x2 N2.B --widen-accessibility
// ATTACK x3 N2.A
// ATTACK x4 N1.D --widen-accessibility
// ATTACK x5 N1.D --widen-accessibility
// ATTACK x6 N2.A
// ATTACK x7 C
// ATTACK x8 N2.B --widen-accessibility
// ATTACK x9 C
// ATTACK x10 C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N1.D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.A.F("s")); T.N = 0; Console.WriteLine(global::N2.B.H("s")); T.N = 0; Console.WriteLine(global::N1.D.F((short)4)); }
  public new static string /*@x1*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::C.H((short)4) : "");
  public new const int /*@x2*/K = 5;
} }
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.B.H("s")); }
  public new static string /*@x3*/H(string a) => T.L(a, "B.H(string)") + (T.N++ < 40 ? global::N2.B.H("s") : "");
  public new const int /*@x4*/K = 6;
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N2.B.H("s")); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.B.K); }
  internal new static string /*@x5*/H(short a) => T.L(a, "C.H(short)");
  internal new static string /*@x6*/H(object a) => T.L(a, "C.H(object)") + C.Prv();
}
namespace N1 { class D : global::N2.B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G(1)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::C.H((object)3)); T.N = 0; Console.WriteLine(global::N1.D.F((short)4)); }
  internal new static string /*@x7*/F(short a) => T.L(a, "D.F(short)") + D.Prv() + (T.N++ < 40 ? global::C.H((short)4) : "");
  internal new const int /*@x8*/K = 8;
  public new static string /*@x9*/G(double a) => T.L(a, "D.G(double)") + (T.N++ < 40 ? global::N2.A.K : "");
  public new static string /*@x10*/G(int a) => T.L(a, "D.G(int)");
} }
class M { static void Main() { global::N2.A.Run(); global::N2.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
