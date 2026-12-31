// ATTACK x1 C
// ATTACK x2 C --widen-accessibility
// ATTACK x3 C
// ATTACK x4 N1.D
// ATTACK x5 N1.D --widen-accessibility
// ATTACK x6 N1.D --widen-accessibility
// ATTACK x7 C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::C.F(1)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); }
  public new static int /*@x1*/K = 5;
}
namespace N2 { class B : global::A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); }
  public new static string /*@x2*/F(short a) => T.L(a, "B.F(short)");
  internal new static int /*@x3*/K => 51;
  public new static string /*@x4*/G(double a) => T.L(a, "B.G(double)") + (T.N++ < 40 ? global::C.F(1) : "");
  public new static string /*@x5*/F(object a) => T.L(a, "B.F(object)");
} }
class C : global::A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); }
  public new static string /*@x6*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? F(1) : "");
}
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); T.N = 0; Console.WriteLine(global::N2.B.F((object)3)); }
  public new const int /*@x7*/K = 8;
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
