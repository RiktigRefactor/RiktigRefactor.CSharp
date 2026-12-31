// ATTACK x1 N2.C
// ATTACK x2 B
// ATTACK x3 N1.A
// ATTACK x4 N1.A
// ATTACK x5 N1.D
// ATTACK x6 B
// ATTACK x7 N1.D
// ATTACK x8 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N1.A.H("s")); T.N = 0; Console.WriteLine(K); }
  public new const int /*@x1*/K = 5;
  internal new static string /*@x2*/H(string a) => T.L(a, "A.H(string)");
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.H("s")); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); }
  internal new static int /*@x3*/K => 51;
}
namespace N2 { class C : global::B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.H("s")); }
  public new static int /*@x4*/K = 7;
  public new static string /*@x5*/G(int a) => T.L(a, "C.G(int)");
  internal new static string /*@x6*/H(double a) => T.L(a, "C.H(double)") + C.Prv() + (T.N++ < 40 ? global::N2.C.G((short)4) : "");
  internal new static string /*@x7*/G(short a) => T.L(a, "C.G(short)") + (T.N++ < 40 ? K : "");
} }
namespace N1 { class D : global::N2.C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); }
  internal new static int /*@x8*/K = 8;
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
