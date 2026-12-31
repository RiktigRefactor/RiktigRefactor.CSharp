// ATTACK x1 B --widen-accessibility
// ATTACK x2 A
// ATTACK x3 D
// ATTACK x4 D --widen-accessibility
// ATTACK x5 A --widen-accessibility
// ATTACK x6 A --widen-accessibility
// ATTACK x7 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::A.G(1)); }
  internal new static string /*@x1*/G(int a) => T.L(a, "A.G(int)") + A.Prv() + (T.N++ < 40 ? global::D.K : "");
}
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.F(1)); T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(global::B.F(1)); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(H((object)3)); }
  public new static string /*@x2*/F(int a) => T.L(a, "B.F(int)") + B.Prv() + (T.N++ < 40 ? global::A.G(1) : "");
  public new static string /*@x3*/H(object a) => T.L(a, "B.H(object)");
}
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.F(1)); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::D.H("s")); T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); T.N = 0; Console.WriteLine(global::B.F(1)); }
  public new static string /*@x4*/G(double a) => T.L(a, "C.G(double)") + (T.N++ < 40 ? global::D.K : "");
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(global::B.F(1)); }
  public new static int /*@x5*/K => 53;
  public new static string /*@x6*/G(short a) => T.L(a, "D.G(short)") + (T.N++ < 40 ? global::A.G(1) : "");
  public new static string /*@x7*/H(string a) => T.L(a, "D.H(string)");
}
class M { static void Main() { global::A.Run(); global::B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
