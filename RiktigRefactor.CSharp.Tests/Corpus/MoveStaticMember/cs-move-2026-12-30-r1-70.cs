// ATTACK x1 N1.D
// ATTACK x2 N1.B --widen-accessibility
// ATTACK x3 N1.B
// ATTACK x4 N2.C
// ATTACK x5 A
// ATTACK x6 A
// ATTACK x7 A --widen-accessibility
// ATTACK x8 N1.D
// ATTACK x9 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.D.G((object)3)); T.N = 0; Console.WriteLine(H((object)3)); T.N = 0; Console.WriteLine(global::N1.D.G((object)3)); T.N = 0; Console.WriteLine(global::N1.D.G((object)3)); }
  public new static int /*@x1*/K = 5;
  public new static string /*@x2*/F(double a) => T.L(a, "A.F(double)") + (T.N++ < 40 ? global::N2.C.G(1) : "");
  internal new static string /*@x3*/H(object a) => T.L(a, "A.H(object)") + A.Prv();
}
namespace N1 { class B : global::A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H("s")); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); T.N = 0; Console.WriteLine(global::N1.D.G((object)3)); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::A.H((object)3)); }
  public new static string /*@x4*/F(int a) => T.L(a, "B.F(int)");
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(1)); T.N = 0; Console.WriteLine(global::N1.D.G((object)3)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::A.H((object)3)); }
  public new static string /*@x5*/H(object a) => T.L(a, "C.H(object)");
  internal new static string /*@x6*/G(int a) => T.L(a, "C.G(int)") + C.Prv();
  public new static string /*@x7*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::A.F(1.5) : "");
  internal new static string /*@x8*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::N1.D.G((object)3) : "");
} }
namespace N1 { class D : global::A { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::A.F(1.5)); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(H((object)3)); }
  public new static string /*@x9*/G(object a) => T.L(a, "D.G(object)") + D.Prv() + (T.N++ < 40 ? global::N1.B.F(1) : "");
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
