// ATTACK x1 B
// ATTACK x2 N2.D
// ATTACK x3 N2.D
// ATTACK x4 N2.D
// ATTACK x5 N2.D --widen-accessibility
// ATTACK x6 N1.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.D.K); }
  internal new static string /*@x1*/F(int a) => T.L(a, "A.F(int)");
  public new const int /*@x2*/K = 5;
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G((short)4)); T.N = 0; Console.WriteLine(global::B.F(1.5)); T.N = 0; Console.WriteLine(global::N1.C.G((short)4)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N1.A.F(1)); }
  internal new static string /*@x3*/F(double a) => T.L(a, "B.F(double)");
  internal new static int /*@x4*/K => 51;
}
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::B.F(1.5)); }
  internal new static string /*@x5*/G(short a) => T.L(a, "C.G(short)") + (T.N++ < 40 ? global::N1.A.K : "");
} }
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N1.C.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N1.A.K); }
  public new const int /*@x6*/K = 8;
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
