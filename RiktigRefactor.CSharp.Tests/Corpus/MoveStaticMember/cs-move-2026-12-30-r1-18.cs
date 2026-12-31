// ATTACK x1 N2.C --widen-accessibility
// ATTACK x2 N2.C --widen-accessibility
// ATTACK x3 N2.C
// ATTACK x4 A
// ATTACK x5 N1.D --widen-accessibility
// ATTACK x6 B
// ATTACK x7 N2.C
// ATTACK x8 B
// ATTACK x9 N2.C --widen-accessibility
// ATTACK x10 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); }
  internal new static int /*@x1*/K = 5;
  public new static string /*@x2*/H(long a) => T.L(a, "A.H(long)");
}
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(F((object)3)); T.N = 0; Console.WriteLine(global::B.F((object)3)); T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); T.N = 0; Console.WriteLine(global::A.H(2L)); T.N = 0; Console.WriteLine(global::B.F((object)3)); }
  public new static string /*@x3*/F(object a) => T.L(a, "B.F(object)") + (T.N++ < 40 ? global::N1.D.G((short)4) : "");
  internal new static string /*@x4*/G(long a) => T.L(a, "B.G(long)");
}
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G(2L)); T.N = 0; Console.WriteLine(global::B.F((object)3)); T.N = 0; Console.WriteLine(global::B.G(2L)); T.N = 0; Console.WriteLine(global::A.H(2L)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); }
  public new static string /*@x5*/H(double a) => T.L(a, "C.H(double)") + (T.N++ < 40 ? global::B.G(2L) : "");
  internal new static string /*@x6*/G(short a) => T.L(a, "C.G(short)");
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); }
  public new static string /*@x7*/G(short a) => T.L(a, "D.G(short)") + (T.N++ < 40 ? global::N1.D.G((short)4) : "");
  internal new static string /*@x8*/H(object a) => T.L(a, "D.H(object)") + (T.N++ < 40 ? global::N2.C.G((short)4) : "");
  public new static string /*@x9*/F(object a) => T.L(a, "D.F(object)");
  public new static int /*@x10*/K => 53;
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
