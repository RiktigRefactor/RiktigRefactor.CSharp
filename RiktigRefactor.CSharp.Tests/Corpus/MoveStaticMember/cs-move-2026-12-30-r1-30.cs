// ATTACK x1 D
// ATTACK x2 D
// ATTACK x3 N2.A
// ATTACK x4 D --widen-accessibility
// ATTACK x5 D --widen-accessibility
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N2.C
// ATTACK x8 N1.B --widen-accessibility
// ATTACK x9 N2.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F("s")); T.N = 0; Console.WriteLine(global::D.H("s")); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); }
  internal new static int /*@x1*/K => 50;
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::D.F("s")); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::D.F("s")); }
  internal new static string /*@x2*/F(string a) => T.L(a, "B.F(string)") + B.Prv() + (T.N++ < 40 ? global::N2.C.G(1.5) : "");
  internal new static string /*@x3*/F(double a) => T.L(a, "B.F(double)") + B.Prv();
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::D.F(2L)); }
  public new static string /*@x4*/F(int a) => T.L(a, "C.F(int)") + C.Prv();
  internal new static string /*@x5*/G(double a) => T.L(a, "C.G(double)") + C.Prv();
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(1.5)); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.F(1)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); T.N = 0; Console.WriteLine(global::N1.B.F(1.5)); }
  internal new static string /*@x6*/H(double a) => T.L(a, "D.H(double)");
  public new static string /*@x7*/F(string a) => T.L(a, "D.F(string)") + (T.N++ < 40 ? global::N2.C.F(1) : "");
  internal new static string /*@x8*/F(long a) => T.L(a, "D.F(long)") + (T.N++ < 40 ? global::D.F(2L) : "");
  internal new static string /*@x9*/H(string a) => T.L(a, "D.H(string)");
}
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
