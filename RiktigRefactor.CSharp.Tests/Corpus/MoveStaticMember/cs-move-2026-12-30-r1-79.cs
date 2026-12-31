// ATTACK x1 N1.B
// ATTACK x2 N1.C
// ATTACK x3 N1.B
// ATTACK x4 A --widen-accessibility
// ATTACK x5 A
// ATTACK x6 A --widen-accessibility
// ATTACK x7 N1.C
// ATTACK x8 N1.B
// ATTACK x9 N1.B
// ATTACK x10 N1.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); }
  public new static string /*@x1*/F(long a) => T.L(a, "A.F(long)") + A.Prv() + (T.N++ < 40 ? global::N1.C.K : "");
  public new static string /*@x2*/F(short a) => T.L(a, "A.F(short)");
  internal new static int /*@x3*/K = 5;
}
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); }
  internal new static int /*@x4*/K => 51;
  public new static string /*@x5*/H(double a) => T.L(a, "B.H(double)");
} }
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::A.F((short)4)); }
  public new static int /*@x6*/K = 7;
} }
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F("s")); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); }
  public new static string /*@x7*/F(short a) => T.L(a, "D.F(short)") + (T.N++ < 40 ? global::N2.D.H((short)4) : "");
  public new static string /*@x8*/H(short a) => T.L(a, "D.H(short)") + (T.N++ < 40 ? K : "");
  internal new const int /*@x9*/K = 8;
  public new static string /*@x10*/F(string a) => T.L(a, "D.F(string)");
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
