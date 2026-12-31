// ATTACK x1 N1.B
// ATTACK x2 N2.A
// ATTACK x3 N2.A
// ATTACK x4 N1.B
// ATTACK x5 N1.B
// ATTACK x6 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.C.K); }
  internal new static int /*@x1*/K => 50;
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N1.B.G(1)); }
  public new static string /*@x2*/G(int a) => T.L(a, "B.G(int)") + B.Prv();
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N1.D.K); }
  internal new static int /*@x3*/K = 7;
  public new static string /*@x4*/F(double a) => T.L(a, "C.F(double)") + (T.N++ < 40 ? global::N2.C.F(1.5) : "");
  public new static string /*@x5*/G(int a) => T.L(a, "C.G(int)");
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::N1.D.K); }
  internal new const int /*@x6*/K = 8;
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
