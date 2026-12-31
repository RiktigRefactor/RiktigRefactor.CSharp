// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 N2.C
// ATTACK x4 N2.C --widen-accessibility
// ATTACK x5 A --widen-accessibility
// ATTACK x6 A
// ATTACK x7 A
// ATTACK x8 N2.D --widen-accessibility
// ATTACK x9 N2.D --widen-accessibility
// ATTACK x10 A
// ATTACK x11 A
// ATTACK x12 N2.D --widen-accessibility
// ATTACK x13 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H("s")); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.H("s")); T.N = 0; Console.WriteLine(global::N2.C.G(2L)); }
  public new static string /*@x1*/F(short a) => T.L(a, "A.F(short)");
  public new static string /*@x2*/G(double a) => T.L(a, "A.G(double)") + (T.N++ < 40 ? global::N1.B.G(1.5) : "");
  internal new static string /*@x3*/H(string a) => T.L(a, "A.H(string)") + A.Prv();
  public new static int /*@x4*/K => 50;
}
namespace N1 { class B : global::A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.H("s")); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.D.K); }
  internal new static string /*@x5*/H(short a) => T.L(a, "B.H(short)") + (T.N++ < 40 ? G(1.5) : "");
  public new static string /*@x6*/G(double a) => T.L(a, "B.G(double)");
  public new static string /*@x7*/G(long a) => T.L(a, "B.G(long)") + (T.N++ < 40 ? H("s") : "");
  public new const int /*@x8*/K = 6;
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); T.N = 0; Console.WriteLine(global::N1.B.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.G(2L)); }
  internal new static string /*@x9*/G(double a) => T.L(a, "C.G(double)");
  public new static int /*@x10*/K => 52;
  internal new static string /*@x11*/G(long a) => T.L(a, "C.G(long)") + C.Prv();
  public new static string /*@x12*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::N2.C.G(1.5) : "");
} }
namespace N2 { class D : global::N2.C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::A.H("s")); }
  internal new const int /*@x13*/K = 8;
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
