// ATTACK x1 C --widen-accessibility
// ATTACK x2 N1.B
// ATTACK x3 N1.B
// ATTACK x4 C
// ATTACK x5 D
// ATTACK x6 N1.A --widen-accessibility
// ATTACK x7 C --widen-accessibility
// ATTACK x8 D --widen-accessibility
// ATTACK x9 N1.A
// ATTACK x10 N1.A --widen-accessibility
// ATTACK x11 N1.B
// ATTACK x12 C
// ATTACK x13 C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F("s")); T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(H(2L)); }
  public new static string /*@x1*/F(long a) => T.L(a, "A.F(long)") + (T.N++ < 40 ? global::D.G(1) : "");
  public new static string /*@x2*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::N1.B.H((short)4) : "");
  internal new static string /*@x3*/G(long a) => T.L(a, "A.G(long)");
  public new static string /*@x4*/H(long a) => T.L(a, "A.H(long)") + (T.N++ < 40 ? global::N1.A.F("s") : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(global::N1.A.G(2L)); T.N = 0; Console.WriteLine(global::N1.A.H(2L)); T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(global::D.F(2L)); }
  public new static string /*@x5*/F(int a) => T.L(a, "B.F(int)");
  public new static string /*@x6*/F(string a) => T.L(a, "B.F(string)") + B.Prv() + (T.N++ < 40 ? global::D.F(2L) : "");
  public new static string /*@x7*/H(short a) => T.L(a, "B.H(short)") + B.Prv() + (T.N++ < 40 ? global::D.F(1) : "");
} }
class C : global::N1.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); T.N = 0; Console.WriteLine(global::N1.A.F(2L)); T.N = 0; Console.WriteLine(global::D.G(1.5)); }
  internal new static string /*@x8*/F(short a) => T.L(a, "C.F(short)") + C.Prv() + (T.N++ < 40 ? global::N1.A.F("s") : "");
  public new static string /*@x9*/H(short a) => T.L(a, "C.H(short)") + (T.N++ < 40 ? global::N1.A.H(2L) : "");
}
class D : global::N1.B { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F(2L)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F(1)); T.N = 0; Console.WriteLine(global::D.G(1)); T.N = 0; Console.WriteLine(global::N1.B.H((short)4)); }
  internal new static string /*@x10*/G(double a) => T.L(a, "D.G(double)");
  internal new static string /*@x11*/F(int a) => T.L(a, "D.F(int)") + (T.N++ < 40 ? F("s") : "");
  public new static string /*@x12*/F(long a) => T.L(a, "D.F(long)") + (T.N++ < 40 ? F(2L) : "");
  public new static string /*@x13*/G(int a) => T.L(a, "D.G(int)");
}
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
