// ATTACK x1 C --widen-accessibility
// ATTACK x2 D
// ATTACK x3 N1.B --widen-accessibility
// ATTACK x4 D
// ATTACK x5 D --widen-accessibility
// ATTACK x6 D --widen-accessibility
// ATTACK x7 N1.B
// ATTACK x8 N1.B
// ATTACK x9 N1.B --widen-accessibility
// ATTACK x10 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.F("s")); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); }
  internal new static string /*@x1*/F(int a) => T.L(a, "A.F(int)");
  public new static int /*@x2*/K = 5;
  internal new static string /*@x3*/H(double a) => T.L(a, "A.H(double)");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.F("s")); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::D.H("s")); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::D.G(1.5)); }
  internal new static int /*@x4*/K => 51;
  public new static string /*@x5*/G(string a) => T.L(a, "B.G(string)") + B.Prv() + (T.N++ < 40 ? global::C.F(1) : "");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N1.A.H(1.5)); T.N = 0; Console.WriteLine(global::C.F("s")); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N1.B.K); }
  public new static string /*@x6*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::C.F(1) : "");
  internal new static string /*@x7*/F(string a) => T.L(a, "C.F(string)") + C.Prv();
}
class D : global::N1.A { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::D.H("s")); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::D.H("s")); T.N = 0; Console.WriteLine(global::C.F(1)); }
  internal new static int /*@x8*/K => 53;
  public new static string /*@x9*/G(double a) => T.L(a, "D.G(double)") + (T.N++ < 40 ? K : "");
  internal new static string /*@x10*/H(string a) => T.L(a, "D.H(string)") + D.Prv() + (T.N++ < 40 ? global::N1.A.F(1) : "");
}
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
