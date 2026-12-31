// ATTACK x1 N2.B
// ATTACK x2 N1.D
// ATTACK x3 N1.D --widen-accessibility
// ATTACK x4 N2.C
// ATTACK x5 N2.C --widen-accessibility
// ATTACK x6 A --widen-accessibility
// ATTACK x7 N2.C --widen-accessibility
// ATTACK x8 N2.B --widen-accessibility
// ATTACK x9 N2.B
// ATTACK x10 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N1.D.F(1)); T.N = 0; Console.WriteLine(H(1)); T.N = 0; Console.WriteLine(global::N2.B.H((short)4)); T.N = 0; Console.WriteLine(global::N2.B.H((short)4)); }
  public new static string /*@x1*/H(int a) => T.L(a, "A.H(int)") + A.Prv();
  internal new static string /*@x2*/G(string a) => T.L(a, "A.G(string)") + (T.N++ < 40 ? global::N1.D.H((short)4) : "");
  public new static string /*@x3*/F(long a) => T.L(a, "A.F(long)");
}
namespace N2 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); T.N = 0; Console.WriteLine(global::A.H(1)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N1.D.F("s")); T.N = 0; Console.WriteLine(global::A.F(2L)); }
  internal new static int /*@x4*/K => 51;
  public new static string /*@x5*/H(short a) => T.L(a, "B.H(short)") + (T.N++ < 40 ? global::N1.D.H(2L) : "");
} }
namespace N2 { class C : global::A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(F(2L)); T.N = 0; Console.WriteLine(global::A.F(2L)); T.N = 0; Console.WriteLine(global::A.H(1)); T.N = 0; Console.WriteLine(global::N2.B.H((short)4)); T.N = 0; Console.WriteLine(global::A.F(2L)); }
  internal new static string /*@x6*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::N1.D.F("s") : "");
} }
namespace N1 { class D : global::A { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); T.N = 0; Console.WriteLine(global::A.H(1)); }
  public new static string /*@x7*/F(string a) => T.L(a, "D.F(string)");
  public new static string /*@x8*/H(short a) => T.L(a, "D.H(short)") + D.Prv() + (T.N++ < 40 ? global::N2.B.H((short)4) : "");
  internal new static string /*@x9*/H(long a) => T.L(a, "D.H(long)") + D.Prv() + (T.N++ < 40 ? F(1) : "");
  public new static string /*@x10*/F(int a) => T.L(a, "D.F(int)") + D.Prv();
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
