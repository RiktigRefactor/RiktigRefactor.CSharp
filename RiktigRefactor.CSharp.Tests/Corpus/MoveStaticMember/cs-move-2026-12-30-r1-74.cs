// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N2.B --widen-accessibility
// ATTACK x3 C
// ATTACK x4 N2.B --widen-accessibility
// ATTACK x5 N2.A
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N2.A
// ATTACK x8 N2.B
// ATTACK x9 C
// ATTACK x10 N2.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G(1.5)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.D.F((short)4)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); }
  public new static string /*@x1*/H(string a) => T.L(a, "A.H(string)");
  internal new static string /*@x2*/G(object a) => T.L(a, "A.G(object)") + A.Prv() + (T.N++ < 40 ? global::N2.A.H(1.5) : "");
  public new static string /*@x3*/H(double a) => T.L(a, "A.H(double)") + (T.N++ < 40 ? global::C.H((short)4) : "");
  public new static string /*@x4*/F(short a) => T.L(a, "A.F(short)") + (T.N++ < 40 ? global::N2.B.G(2L) : "");
} }
namespace N2 { class B : global::N2.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F((short)4)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::C.G(1.5)); }
  public new static string /*@x5*/G(long a) => T.L(a, "B.G(long)");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); }
  public new static string /*@x6*/G(double a) => T.L(a, "C.G(double)");
  internal new static int /*@x7*/K = 7;
  public new static string /*@x8*/H(short a) => T.L(a, "C.H(short)");
}
namespace N1 { class D : global::C { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.G((object)3)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); T.N = 0; Console.WriteLine(global::N1.D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.A.F((short)4)); }
  internal new static string /*@x9*/G(double a) => T.L(a, "D.G(double)");
  public new static string /*@x10*/F(short a) => T.L(a, "D.F(short)");
} }
class M { static void Main() { global::N2.A.Run(); global::N2.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
