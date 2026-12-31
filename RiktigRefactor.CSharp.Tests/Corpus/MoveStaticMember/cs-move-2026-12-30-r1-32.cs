// ATTACK x1 N1.D
// ATTACK x2 N1.D --widen-accessibility
// ATTACK x3 A --widen-accessibility
// ATTACK x4 A --widen-accessibility
// ATTACK x5 B --widen-accessibility
// ATTACK x6 A
// ATTACK x7 A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F(1)); T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::B.F(1.5)); }
  public new static string /*@x1*/H(double a) => T.L(a, "A.H(double)");
}
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); }
  public new static string /*@x2*/F(double a) => T.L(a, "B.F(double)");
  public new static int /*@x3*/K => 51;
}
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::A.H(1.5)); }
  public new static string /*@x4*/F(string a) => T.L(a, "C.F(string)") + C.Prv();
  public new static string /*@x5*/G(object a) => T.L(a, "C.G(object)") + C.Prv() + (T.N++ < 40 ? global::B.F(1.5) : "");
}
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::C.F("s")); }
  internal new static int /*@x6*/K = 8;
  public new static string /*@x7*/F(int a) => T.L(a, "D.F(int)") + D.Prv() + (T.N++ < 40 ? global::A.H(1.5) : "");
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
