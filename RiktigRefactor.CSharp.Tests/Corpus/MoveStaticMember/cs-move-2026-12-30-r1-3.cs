// ATTACK x1 N2.B
// ATTACK x2 N2.C --widen-accessibility
// ATTACK x3 N2.B --widen-accessibility
// ATTACK x4 D --widen-accessibility
// ATTACK x5 D --widen-accessibility
// ATTACK x6 N2.B
// ATTACK x7 A
// ATTACK x8 N2.B
// ATTACK x9 A
// ATTACK x10 N2.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.H(1)); T.N = 0; Console.WriteLine(global::D.H(1)); T.N = 0; Console.WriteLine(global::N2.B.G((short)4)); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); }
  internal new static string /*@x1*/H(double a) => T.L(a, "A.H(double)") + (T.N++ < 40 ? global::N2.B.G(1.5) : "");
  internal new static string /*@x2*/G(long a) => T.L(a, "A.G(long)");
  public new static int /*@x3*/K => 50;
}
namespace N2 { class B : global::A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.H(1)); T.N = 0; Console.WriteLine(global::D.H(1)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F((object)3)); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); }
  public new static string /*@x4*/G(short a) => T.L(a, "B.G(short)") + B.Prv();
  internal new static string /*@x5*/G(double a) => T.L(a, "B.G(double)");
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(F((object)3)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F((object)3)); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); }
  internal new static string /*@x6*/F(short a) => T.L(a, "C.F(short)") + (T.N++ < 40 ? global::N2.B.G(1.5) : "");
  public new static string /*@x7*/F(long a) => T.L(a, "C.F(long)");
  public new static string /*@x8*/F(object a) => T.L(a, "C.F(object)") + C.Prv();
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); }
  internal new static int /*@x9*/K = 8;
  public new static string /*@x10*/H(int a) => T.L(a, "D.H(int)") + (T.N++ < 40 ? global::N2.C.F((short)4) : "");
}
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
