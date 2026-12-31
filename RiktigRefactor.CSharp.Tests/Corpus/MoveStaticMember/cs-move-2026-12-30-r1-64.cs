// ATTACK x1 N2.C
// ATTACK x2 N2.D
// ATTACK x3 N2.C --widen-accessibility
// ATTACK x4 N1.A
// ATTACK x5 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F(2L)); T.N = 0; Console.WriteLine(global::B.F("s")); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::N1.A.G(1)); }
  public new static string /*@x1*/G(int a) => T.L(a, "A.G(int)") + A.Prv() + (T.N++ < 40 ? global::N1.A.K : "");
  internal new const int /*@x2*/K = 5;
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F(2L)); T.N = 0; Console.WriteLine(global::B.F("s")); T.N = 0; Console.WriteLine(global::N1.A.G(1)); }
  internal new static string /*@x3*/F(string a) => T.L(a, "B.F(string)") + (T.N++ < 40 ? global::N1.A.K : "");
}
namespace N2 { class C : global::N1.A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(global::N2.D.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F(2L)); }
  public new static string /*@x4*/F(long a) => T.L(a, "C.F(long)") + C.Prv();
} }
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.F("s")); T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N1.A.K); }
  public new static string /*@x5*/F(double a) => T.L(a, "D.F(double)") + D.Prv();
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
