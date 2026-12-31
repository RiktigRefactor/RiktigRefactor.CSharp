// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 N1.B
// ATTACK x3 D
// ATTACK x4 A
// ATTACK x5 D
// ATTACK x6 A
// ATTACK x7 N1.B
// ATTACK x8 N1.C
// ATTACK x9 N1.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H(2L)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::N1.C.G(1.5)); }
  public new static string /*@x1*/F(int a) => T.L(a, "A.F(int)");
  public new static int /*@x2*/K => 50;
  public new static string /*@x3*/F(object a) => T.L(a, "A.F(object)");
}
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::A.F(1)); }
  public new static string /*@x4*/H(long a) => T.L(a, "B.H(long)") + B.Prv() + (T.N++ < 40 ? global::D.G(1) : "");
  internal new static string /*@x5*/H(string a) => T.L(a, "B.H(string)") + (T.N++ < 40 ? global::D.G(1) : "");
} }
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::A.F(1)); T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::A.F((object)3)); }
  internal new static string /*@x6*/G(int a) => T.L(a, "C.G(int)") + (T.N++ < 40 ? global::N1.C.G(1) : "");
  public new static string /*@x7*/G(double a) => T.L(a, "C.G(double)") + C.Prv() + (T.N++ < 40 ? global::D.G(1) : "");
} }
class D : global::N1.B { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::A.F(1)); }
  public new static string /*@x8*/F(short a) => T.L(a, "D.F(short)") + D.Prv() + (T.N++ < 40 ? F((short)4) : "");
  public new static string /*@x9*/G(int a) => T.L(a, "D.G(int)");
}
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
