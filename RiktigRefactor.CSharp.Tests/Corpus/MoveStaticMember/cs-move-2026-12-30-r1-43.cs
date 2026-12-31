// ATTACK x1 N1.B
// ATTACK x2 N2.C
// ATTACK x3 D
// ATTACK x4 D --widen-accessibility
// ATTACK x5 D --widen-accessibility
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 A --widen-accessibility
// ATTACK x8 N2.C --widen-accessibility
// ATTACK x9 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); T.N = 0; Console.WriteLine(global::D.G("s")); T.N = 0; Console.WriteLine(global::D.G("s")); }
  internal new const int /*@x1*/K = 5;
  public new static string /*@x2*/H(double a) => T.L(a, "A.H(double)");
}
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.B.F("s")); }
  public new static string /*@x3*/F(int a) => T.L(a, "B.F(int)");
  internal new static string /*@x4*/F(string a) => T.L(a, "B.F(string)") + (T.N++ < 40 ? global::A.H(1.5) : "");
} }
namespace N2 { class C : global::N1.B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::D.G("s")); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::D.F(2L)); }
  internal new static string /*@x5*/F(long a) => T.L(a, "C.F(long)") + (T.N++ < 40 ? global::D.F(2L) : "");
  internal new static int /*@x6*/K = 7;
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); T.N = 0; Console.WriteLine(G("s")); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(G("s")); }
  internal new static string /*@x7*/G(string a) => T.L(a, "D.G(string)") + D.Prv() + (T.N++ < 40 ? global::A.H(1.5) : "");
  public new static string /*@x8*/F(int a) => T.L(a, "D.F(int)");
  public new static string /*@x9*/F(long a) => T.L(a, "D.F(long)") + (T.N++ < 40 ? global::A.K : "");
}
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
