// ATTACK x1 B --widen-accessibility
// ATTACK x2 N1.D
// ATTACK x3 C --widen-accessibility
// ATTACK x4 N1.D
// ATTACK x5 C --widen-accessibility
// ATTACK x6 B --widen-accessibility
// ATTACK x7 A --widen-accessibility
// ATTACK x8 N1.D --widen-accessibility
// ATTACK x9 C
// ATTACK x10 A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::B.H(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(H(1.5)); T.N = 0; Console.WriteLine(F(1.5)); }
  public new static string /*@x1*/H(double a) => T.L(a, "A.H(double)");
  internal new static string /*@x2*/G(double a) => T.L(a, "A.G(double)");
  internal new static string /*@x3*/F(double a) => T.L(a, "A.F(double)") + (T.N++ < 40 ? global::C.F((object)3) : "");
}
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::A.F(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); }
  internal new static int /*@x4*/K = 6;
  internal new static string /*@x5*/H(double a) => T.L(a, "B.H(double)");
}
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G(1)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); }
  internal new static string /*@x6*/H(int a) => T.L(a, "C.H(int)");
  internal new static string /*@x7*/F(object a) => T.L(a, "C.F(object)");
  internal new static int /*@x8*/K = 7;
}
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G(1)); T.N = 0; Console.WriteLine(global::B.H(1.5)); T.N = 0; Console.WriteLine(global::A.F(1.5)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::A.G(1.5)); }
  internal new static string /*@x9*/G(long a) => T.L(a, "D.G(long)");
  public new static string /*@x10*/G(int a) => T.L(a, "D.G(int)") + D.Prv();
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
