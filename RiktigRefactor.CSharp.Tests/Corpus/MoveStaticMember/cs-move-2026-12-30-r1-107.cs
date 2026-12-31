// ATTACK x1 N2.C --widen-accessibility
// ATTACK x2 N2.B
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 N2.C
// ATTACK x5 A --widen-accessibility
// ATTACK x6 N2.D --widen-accessibility
// ATTACK x7 N2.D --widen-accessibility
// ATTACK x8 N2.B
// ATTACK x9 N2.C --widen-accessibility
// ATTACK x10 A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.G(2L)); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); }
  public new static string /*@x1*/F(object a) => T.L(a, "A.F(object)");
  internal new static string /*@x2*/H(double a) => T.L(a, "A.H(double)") + A.Prv() + (T.N++ < 40 ? global::A.F((object)3) : "");
  public new static string /*@x3*/F(short a) => T.L(a, "A.F(short)");
  public new static string /*@x4*/H(object a) => T.L(a, "A.H(object)") + (T.N++ < 40 ? global::N2.D.F("s") : "");
}
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F(1)); T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); T.N = 0; Console.WriteLine(G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F(1)); }
  public new static string /*@x5*/G(double a) => T.L(a, "B.G(double)");
  internal new static string /*@x6*/G(long a) => T.L(a, "B.G(long)");
} }
namespace N2 { class C : global::A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.F("s")); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.C.F(1)); }
  internal new static string /*@x7*/G(object a) => T.L(a, "C.G(object)");
  internal new static string /*@x8*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::N2.C.F(1) : "");
} }
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N2.B.G(2L)); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(G(2L)); }
  public new static string /*@x9*/F(string a) => T.L(a, "D.F(string)") + D.Prv();
  public new static string /*@x10*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? global::A.H(1.5) : "");
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
