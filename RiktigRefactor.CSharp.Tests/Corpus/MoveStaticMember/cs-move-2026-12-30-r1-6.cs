// ATTACK x1 B
// ATTACK x2 B --widen-accessibility
// ATTACK x3 N1.C
// ATTACK x4 B --widen-accessibility
// ATTACK x5 N1.D
// ATTACK x6 B --widen-accessibility
// ATTACK x7 B
// ATTACK x8 N1.C --widen-accessibility
// ATTACK x9 B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.H(1)); T.N = 0; Console.WriteLine(global::N1.D.H(1)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); }
  internal new static string /*@x1*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? global::N1.D.H(1) : "");
  internal new static int /*@x2*/K => 50;
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.C.H(1)); T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.C.H(1)); }
  public new static string /*@x3*/G(double a) => T.L(a, "B.G(double)") + (T.N++ < 40 ? global::N1.C.H(1) : "");
}
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H(1)); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N1.C.H("s")); }
  public new static string /*@x4*/F(string a) => T.L(a, "C.F(string)") + C.Prv();
  public new static string /*@x5*/H(int a) => T.L(a, "C.H(int)") + C.Prv() + (T.N++ < 40 ? global::N1.C.H(1) : "");
  public new static string /*@x6*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::N1.D.K : "");
} }
namespace N1 { class D : global::B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.F("s")); T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::N1.D.H(1)); T.N = 0; Console.WriteLine(global::N1.C.F("s")); }
  public new const int /*@x7*/K = 8;
  internal new static string /*@x8*/G(short a) => T.L(a, "D.G(short)") + (T.N++ < 40 ? global::N1.D.K : "");
  public new static string /*@x9*/H(int a) => T.L(a, "D.H(int)") + (T.N++ < 40 ? G(1.5) : "");
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
