// ATTACK x1 N1.B
// ATTACK x2 N2.C --widen-accessibility
// ATTACK x3 D
// ATTACK x4 D
// ATTACK x5 D
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N1.B --widen-accessibility
// ATTACK x8 D --widen-accessibility
// ATTACK x9 N1.B --widen-accessibility
// ATTACK x10 N2.C
// ATTACK x11 N1.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::D.H((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F(1)); T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::N2.A.H((short)4)); }
  public new static string /*@x1*/H(short a) => T.L(a, "A.H(short)");
  public new static string /*@x2*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::N1.B.F(1) : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(F(1)); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::D.F(2L)); }
  internal new static string /*@x3*/F(int a) => T.L(a, "B.F(int)");
  public new static string /*@x4*/G(string a) => T.L(a, "B.G(string)") + B.Prv();
  internal new static int /*@x5*/K = 6;
} }
namespace N2 { class C : global::N1.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::D.F((object)3)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::D.F((object)3)); T.N = 0; Console.WriteLine(G((short)4)); }
  internal new static string /*@x6*/G(short a) => T.L(a, "C.G(short)") + (T.N++ < 40 ? global::N1.B.F(1) : "");
  public new static string /*@x7*/H(object a) => T.L(a, "C.H(object)") + C.Prv();
  internal new static string /*@x8*/F(double a) => T.L(a, "C.F(double)") + (T.N++ < 40 ? global::N2.C.G((short)4) : "");
} }
class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(1)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::D.F((object)3)); }
  internal new static string /*@x9*/F(long a) => T.L(a, "D.F(long)") + (T.N++ < 40 ? global::N2.C.G((short)4) : "");
  public new static string /*@x10*/H(object a) => T.L(a, "D.H(object)") + (T.N++ < 40 ? global::D.F((object)3) : "");
  internal new static string /*@x11*/F(object a) => T.L(a, "D.F(object)") + (T.N++ < 40 ? global::N2.A.H((short)4) : "");
}
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
