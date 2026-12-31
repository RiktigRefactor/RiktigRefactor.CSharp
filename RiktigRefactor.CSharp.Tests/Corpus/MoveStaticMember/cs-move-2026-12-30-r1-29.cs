// ATTACK x1 B --widen-accessibility
// ATTACK x2 N1.C
// ATTACK x3 N1.C
// ATTACK x4 N2.D
// ATTACK x5 N2.A
// ATTACK x6 N2.A
// ATTACK x7 N2.A
// ATTACK x8 N2.A
// ATTACK x9 B --widen-accessibility
// ATTACK x10 B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.A.F("s")); T.N = 0; Console.WriteLine(global::N1.C.G(1.5)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N1.C.K); }
  public new const int /*@x1*/K = 5;
  internal new static string /*@x2*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::N1.C.K : "");
  internal new static string /*@x3*/G(object a) => T.L(a, "A.G(object)");
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::B.G("s")); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.G("s")); }
  internal new const int /*@x4*/K = 6;
  internal new static string /*@x5*/G(string a) => T.L(a, "B.G(string)") + (T.N++ < 40 ? global::N2.A.G((object)3) : "");
}
namespace N1 { class C : global::B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.A.G((object)3)); T.N = 0; Console.WriteLine(global::N1.C.G("s")); T.N = 0; Console.WriteLine(global::N2.A.F("s")); T.N = 0; Console.WriteLine(G("s")); }
  internal new static string /*@x6*/G(double a) => T.L(a, "C.G(double)");
  public new static int /*@x7*/K = 7;
  internal new static string /*@x8*/G(string a) => T.L(a, "C.G(string)") + C.Prv();
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.A.G((object)3)); T.N = 0; Console.WriteLine(global::N1.C.G(1.5)); T.N = 0; Console.WriteLine(global::N1.C.G("s")); }
  public new static string /*@x9*/H(object a) => T.L(a, "D.H(object)") + D.Prv() + (T.N++ < 40 ? global::N2.A.K : "");
  public new static int /*@x10*/K => 53;
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
