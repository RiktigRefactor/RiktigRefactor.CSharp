// ATTACK x1 N2.C --widen-accessibility
// ATTACK x2 D --widen-accessibility
// ATTACK x3 N1.B
// ATTACK x4 N2.A
// ATTACK x5 D --widen-accessibility
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N2.C --widen-accessibility
// ATTACK x8 D --widen-accessibility
// ATTACK x9 N2.A
// ATTACK x10 N2.C --widen-accessibility
// ATTACK x11 N2.A --widen-accessibility
// ATTACK x12 N2.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); T.N = 0; Console.WriteLine(global::D.H(1.5)); }
  internal new static string /*@x1*/G(long a) => T.L(a, "A.G(long)");
  internal new static string /*@x2*/F(short a) => T.L(a, "A.F(short)");
  public new const int /*@x3*/K = 5;
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.G(2L)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::D.H(1.5)); }
  internal new static int /*@x4*/K = 6;
  internal new static string /*@x5*/G(short a) => T.L(a, "B.G(short)") + (T.N++ < 40 ? global::N2.A.G(2L) : "");
  internal new static string /*@x6*/G(double a) => T.L(a, "B.G(double)") + B.Prv();
  public new static string /*@x7*/H(double a) => T.L(a, "B.H(double)") + B.Prv() + (T.N++ < 40 ? global::N2.A.K : "");
} }
namespace N2 { class C : global::N1.B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.G(2L)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.C.F((object)3)); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); }
  public new static string /*@x8*/F(object a) => T.L(a, "C.F(object)") + C.Prv();
  internal new static string /*@x9*/G(short a) => T.L(a, "C.G(short)");
} }
class D : global::N2.A { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::N2.A.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::D.F(1.5)); }
  internal new static int /*@x10*/K => 53;
  internal new static string /*@x11*/H(double a) => T.L(a, "D.H(double)");
  public new static string /*@x12*/F(double a) => T.L(a, "D.F(double)");
}
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
