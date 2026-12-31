// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 N1.A --widen-accessibility
// ATTACK x3 N1.A --widen-accessibility
// ATTACK x4 N1.D
// ATTACK x5 N1.A
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 N1.A --widen-accessibility
// ATTACK x8 N2.C
// ATTACK x9 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H(1)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(G("s")); T.N = 0; Console.WriteLine(global::N1.D.H(1)); T.N = 0; Console.WriteLine(G("s")); }
  public new static string /*@x1*/G(string a) => T.L(a, "A.G(string)");
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G(1)); T.N = 0; Console.WriteLine(global::N1.A.G("s")); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.H(2L)); }
  internal new static string /*@x2*/F(object a) => T.L(a, "B.F(object)") + (T.N++ < 40 ? global::N1.D.H(1.5) : "");
  internal new static string /*@x3*/H(object a) => T.L(a, "B.H(object)") + (T.N++ < 40 ? global::N1.D.H(1.5) : "");
  internal new static string /*@x4*/H(long a) => T.L(a, "B.H(long)") + (T.N++ < 40 ? global::N1.A.G("s") : "");
} }
namespace N2 { class C : global::N1.A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); }
  public new static int /*@x5*/K = 7;
} }
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N1.B.H((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.H(2L)); }
  public new static string /*@x6*/H(long a) => T.L(a, "D.H(long)") + D.Prv();
  internal new static string /*@x7*/H(double a) => T.L(a, "D.H(double)");
  internal new static string /*@x8*/H(int a) => T.L(a, "D.H(int)");
  public new static string /*@x9*/G(int a) => T.L(a, "D.G(int)") + D.Prv() + (T.N++ < 40 ? global::N1.B.F((object)3) : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
