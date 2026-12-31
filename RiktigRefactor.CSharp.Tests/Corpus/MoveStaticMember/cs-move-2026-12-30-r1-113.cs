// ATTACK x1 N1.D
// ATTACK x2 N1.D --widen-accessibility
// ATTACK x3 N1.D
// ATTACK x4 A
// ATTACK x5 N1.D
// ATTACK x6 A --widen-accessibility
// ATTACK x7 N2.C
// ATTACK x8 N2.B
// ATTACK x9 N1.D --widen-accessibility
// ATTACK x10 N2.B --widen-accessibility
// ATTACK x11 N2.B --widen-accessibility
// ATTACK x12 N2.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.B.H("s")); T.N = 0; Console.WriteLine(global::A.H((object)3)); }
  public new static string /*@x1*/G(double a) => T.L(a, "A.G(double)") + A.Prv();
  public new static string /*@x2*/H(string a) => T.L(a, "A.H(string)") + (T.N++ < 40 ? global::N2.C.G(1.5) : "");
  public new static string /*@x3*/H(object a) => T.L(a, "A.H(object)");
}
namespace N2 { class B : global::A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); }
  internal new static string /*@x4*/H(string a) => T.L(a, "B.H(string)");
  public new static string /*@x5*/G(string a) => T.L(a, "B.G(string)") + B.Prv();
  internal new static int /*@x6*/K => 51;
  public new static string /*@x7*/F(double a) => T.L(a, "B.F(double)");
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::N2.B.H("s")); T.N = 0; Console.WriteLine(global::N2.B.G("s")); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::A.H((object)3)); }
  public new static string /*@x8*/G(double a) => T.L(a, "C.G(double)") + (T.N++ < 40 ? global::A.G(1.5) : "");
  internal new static string /*@x9*/H(short a) => T.L(a, "C.H(short)") + (T.N++ < 40 ? global::N2.B.F(1.5) : "");
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.G("s")); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(H((short)4)); }
  public new static int /*@x10*/K = 8;
  public new static string /*@x11*/H(short a) => T.L(a, "D.H(short)") + D.Prv() + (T.N++ < 40 ? global::N2.B.H("s") : "");
  internal new static string /*@x12*/G(long a) => T.L(a, "D.G(long)");
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
