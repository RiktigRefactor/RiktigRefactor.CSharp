// ATTACK x1 B --widen-accessibility
// ATTACK x2 N2.C
// ATTACK x3 N2.C
// ATTACK x4 B
// ATTACK x5 N2.A --widen-accessibility
// ATTACK x6 N2.C
// ATTACK x7 N2.A
// ATTACK x8 D --widen-accessibility
// ATTACK x9 N2.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F(1)); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F(1)); }
  internal new static string /*@x1*/G(short a) => T.L(a, "A.G(short)") + (T.N++ < 40 ? G(2L) : "");
  internal new const int /*@x2*/K = 5;
  public new static string /*@x3*/F(short a) => T.L(a, "A.F(short)") + A.Prv();
  internal new static string /*@x4*/G(long a) => T.L(a, "A.G(long)");
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G(1.5)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.A.G(2L)); }
  public new static string /*@x5*/G(double a) => T.L(a, "B.G(double)") + B.Prv() + (T.N++ < 40 ? global::N2.C.H(1.5) : "");
  public new static int /*@x6*/K = 6;
}
namespace N2 { class C : global::N2.A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(G(2L)); T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.A.K); }
  internal new static string /*@x7*/F(int a) => T.L(a, "C.F(int)");
  internal new static string /*@x8*/H(double a) => T.L(a, "C.H(double)");
} }
class D : global::N2.A { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.A.G(2L)); }
  public new static string /*@x9*/F(short a) => T.L(a, "D.F(short)");
}
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
