// ATTACK x1 N2.D
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 N1.C --widen-accessibility
// ATTACK x4 N1.C --widen-accessibility
// ATTACK x5 N2.D
// ATTACK x6 N2.D
// ATTACK x7 N1.A
// ATTACK x8 N1.A --widen-accessibility
// ATTACK x9 N1.A
// ATTACK x10 N2.D
// ATTACK x11 B --widen-accessibility
// ATTACK x12 N1.A
// ATTACK x13 N1.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N1.A.F(1)); T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); }
  internal new static string /*@x1*/F(int a) => T.L(a, "A.F(int)");
  internal new static string /*@x2*/F(object a) => T.L(a, "A.F(object)");
  public new static int /*@x3*/K => 50;
} }
class B : global::N1.A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N1.C.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.F(2L)); T.N = 0; Console.WriteLine(global::B.G(1)); }
  internal new static string /*@x4*/G(long a) => T.L(a, "B.G(long)");
  public new static string /*@x5*/H(string a) => T.L(a, "B.H(string)") + B.Prv();
  internal new static string /*@x6*/G(int a) => T.L(a, "B.G(int)") + B.Prv();
  internal new static string /*@x7*/H(short a) => T.L(a, "B.H(short)") + (T.N++ < 40 ? global::N2.D.H(1) : "");
}
namespace N1 { class C : global::N1.A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); T.N = 0; Console.WriteLine(global::B.H("s")); T.N = 0; Console.WriteLine(global::N1.C.H(1.5)); T.N = 0; Console.WriteLine(G(2L)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); }
  internal new static string /*@x8*/H(double a) => T.L(a, "C.H(double)");
  public new static string /*@x9*/G(long a) => T.L(a, "C.G(long)");
  public new static string /*@x10*/F(long a) => T.L(a, "C.F(long)") + C.Prv() + (T.N++ < 40 ? global::N2.D.K : "");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.H((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F((object)3)); T.N = 0; Console.WriteLine(global::N1.C.H(1.5)); T.N = 0; Console.WriteLine(global::B.G(2L)); T.N = 0; Console.WriteLine(global::N1.A.K); }
  public new static string /*@x11*/F(object a) => T.L(a, "D.F(object)") + D.Prv() + (T.N++ < 40 ? global::N1.A.F((object)3) : "");
  public new static int /*@x12*/K => 53;
  public new static string /*@x13*/H(int a) => T.L(a, "D.H(int)");
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
