// ATTACK x1 N2.D
// ATTACK x2 N1.C
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 N1.C --widen-accessibility
// ATTACK x5 N2.D --widen-accessibility
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 N1.A
// ATTACK x8 N1.C --widen-accessibility
// ATTACK x9 N1.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.H((object)3)); T.N = 0; Console.WriteLine(global::N1.C.F(2L)); T.N = 0; Console.WriteLine(global::N2.D.G("s")); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.D.K); }
  public new static string /*@x1*/G(int a) => T.L(a, "A.G(int)");
  public new const int /*@x2*/K = 5;
  public new static string /*@x3*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? global::N1.A.F((object)3) : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(G(1.5)); T.N = 0; Console.WriteLine(global::N1.C.F(2L)); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); }
  public new static string /*@x4*/G(double a) => T.L(a, "B.G(double)");
} }
namespace N1 { class C : global::N1.B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(F(2L)); T.N = 0; Console.WriteLine(global::N2.D.K); }
  public new static string /*@x5*/F(long a) => T.L(a, "C.F(long)") + (T.N++ < 40 ? global::N1.A.G(1) : "");
  internal new static string /*@x6*/H(object a) => T.L(a, "C.H(object)") + C.Prv();
} }
namespace N2 { class D : global::N1.B { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); T.N = 0; Console.WriteLine(K); }
  internal new static string /*@x7*/G(short a) => T.L(a, "D.G(short)");
  public new static string /*@x8*/G(string a) => T.L(a, "D.G(string)");
  public new const int /*@x9*/K = 8;
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
