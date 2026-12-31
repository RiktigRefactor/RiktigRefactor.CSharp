// ATTACK x1 N1.C --widen-accessibility
// ATTACK x2 N1.C
// ATTACK x3 B
// ATTACK x4 N1.C
// ATTACK x5 D --widen-accessibility
// ATTACK x6 D --widen-accessibility
// ATTACK x7 B
// ATTACK x8 B
// ATTACK x9 N1.C --widen-accessibility
// ATTACK x10 N1.C
// ATTACK x11 N1.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::B.K); }
  internal new const int /*@x1*/K = 5;
  internal new static string /*@x2*/F(short a) => T.L(a, "A.F(short)") + A.Prv() + (T.N++ < 40 ? global::N1.C.G(1) : "");
  public new static string /*@x3*/G(double a) => T.L(a, "A.G(double)") + A.Prv() + (T.N++ < 40 ? global::B.K : "");
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(global::D.G(2L)); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(global::D.K); }
  internal new static int /*@x4*/K = 6;
}
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G(1)); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); }
  internal new static string /*@x5*/G(int a) => T.L(a, "C.G(int)") + (T.N++ < 40 ? global::N1.C.G(1) : "");
  internal new const int /*@x6*/K = 7;
  internal new static string /*@x7*/G(long a) => T.L(a, "C.G(long)");
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.K); }
  public new static string /*@x8*/G(long a) => T.L(a, "D.G(long)") + D.Prv() + (T.N++ < 40 ? global::N1.C.G(1) : "");
  public new static string /*@x9*/G(int a) => T.L(a, "D.G(int)") + (T.N++ < 40 ? K : "");
  internal new static string /*@x10*/G(short a) => T.L(a, "D.G(short)");
  internal new const int /*@x11*/K = 8;
}
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
