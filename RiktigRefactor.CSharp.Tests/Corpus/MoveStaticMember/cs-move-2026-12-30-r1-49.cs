// ATTACK x1 N1.C
// ATTACK x2 D --widen-accessibility
// ATTACK x3 N1.B
// ATTACK x4 N1.C
// ATTACK x5 N1.C --widen-accessibility
// ATTACK x6 N1.C
// ATTACK x7 D
// ATTACK x8 N1.B --widen-accessibility
// ATTACK x9 D
// ATTACK x10 A --widen-accessibility
// ATTACK x11 N1.C
// ATTACK x12 N1.B
// ATTACK x13 N1.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::D.G((short)4)); }
  internal new static string /*@x1*/G(string a) => T.L(a, "A.G(string)");
  internal new static string /*@x2*/F(short a) => T.L(a, "A.F(short)");
  public new static string /*@x3*/G(double a) => T.L(a, "A.G(double)") + A.Prv();
}
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::A.G("s")); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(F(2L)); }
  public new static string /*@x4*/H(string a) => T.L(a, "B.H(string)");
  public new static string /*@x5*/F(long a) => T.L(a, "B.F(long)") + (T.N++ < 40 ? global::N1.C.H((short)4) : "");
  public new static string /*@x6*/G(int a) => T.L(a, "B.G(int)") + (T.N++ < 40 ? global::A.F((short)4) : "");
} }
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F(1.5)); T.N = 0; Console.WriteLine(global::A.G("s")); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::A.G("s")); }
  public new static int /*@x7*/K = 7;
  public new static string /*@x8*/H(short a) => T.L(a, "C.H(short)");
  public new static string /*@x9*/F(short a) => T.L(a, "C.F(short)");
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::N1.B.H("s")); T.N = 0; Console.WriteLine(global::A.F((short)4)); }
  internal new static string /*@x10*/G(short a) => T.L(a, "D.G(short)");
  internal new static string /*@x11*/F(double a) => T.L(a, "D.F(double)") + (T.N++ < 40 ? G((short)4) : "");
  internal new static string /*@x12*/H(double a) => T.L(a, "D.H(double)");
  public new static string /*@x13*/H(long a) => T.L(a, "D.H(long)") + (T.N++ < 40 ? global::N1.B.F(2L) : "");
}
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
