// ATTACK x1 B --widen-accessibility
// ATTACK x2 B
// ATTACK x3 N2.D
// ATTACK x4 N1.C --widen-accessibility
// ATTACK x5 N2.A
// ATTACK x6 B
// ATTACK x7 N2.A --widen-accessibility
// ATTACK x8 N1.C --widen-accessibility
// ATTACK x9 N2.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G(1)); T.N = 0; Console.WriteLine(F((object)3)); T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::B.F(1.5)); }
  public new static string /*@x1*/G(int a) => T.L(a, "A.G(int)") + A.Prv();
  public new static string /*@x2*/H(double a) => T.L(a, "A.H(double)") + A.Prv() + (T.N++ < 40 ? global::N1.C.K : "");
  internal new static string /*@x3*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? global::N2.D.G(1.5) : "");
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::N1.C.G("s")); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); }
  internal new static string /*@x4*/F(double a) => T.L(a, "B.F(double)") + B.Prv() + (T.N++ < 40 ? global::N2.D.G(1) : "");
  internal new static string /*@x5*/G(int a) => T.L(a, "B.G(int)") + (T.N++ < 40 ? G(1) : "");
}
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G(1)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N1.C.G("s")); T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); }
  public new const int /*@x6*/K = 7;
  public new static string /*@x7*/G(string a) => T.L(a, "C.G(string)") + C.Prv();
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::N1.C.G("s")); T.N = 0; Console.WriteLine(global::N1.C.G("s")); T.N = 0; Console.WriteLine(G(1)); }
  internal new static string /*@x8*/G(int a) => T.L(a, "D.G(int)") + D.Prv() + (T.N++ < 40 ? global::N2.D.G(1.5) : "");
  public new static string /*@x9*/G(double a) => T.L(a, "D.G(double)");
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
