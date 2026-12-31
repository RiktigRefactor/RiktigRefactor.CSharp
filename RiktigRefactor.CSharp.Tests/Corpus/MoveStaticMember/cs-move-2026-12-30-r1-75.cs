// ATTACK x1 N1.C
// ATTACK x2 N1.C
// ATTACK x3 N1.D
// ATTACK x4 N1.D --widen-accessibility
// ATTACK x5 N1.C --widen-accessibility
// ATTACK x6 N1.C --widen-accessibility
// ATTACK x7 N2.B
// ATTACK x8 N2.B --widen-accessibility
// ATTACK x9 N1.C --widen-accessibility
// ATTACK x10 N1.A --widen-accessibility
// ATTACK x11 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(global::N1.A.H(1)); T.N = 0; Console.WriteLine(global::N2.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G("s")); }
  public new static string /*@x1*/F(short a) => T.L(a, "A.F(short)");
  internal new static string /*@x2*/H(int a) => T.L(a, "A.H(int)") + (T.N++ < 40 ? global::N2.B.H(1.5) : "");
  public new static string /*@x3*/H(object a) => T.L(a, "A.H(object)") + (T.N++ < 40 ? global::N1.A.F((short)4) : "");
} }
namespace N2 { class B : global::N1.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::N1.C.G((object)3)); T.N = 0; Console.WriteLine(global::N1.D.F(1)); T.N = 0; Console.WriteLine(global::N1.C.G((object)3)); T.N = 0; Console.WriteLine(global::N2.B.H(1.5)); }
  public new static string /*@x4*/H(double a) => T.L(a, "B.H(double)") + (T.N++ < 40 ? global::N2.B.F("s") : "");
  public new static int /*@x5*/K = 6;
  internal new static string /*@x6*/F(string a) => T.L(a, "B.F(string)");
} }
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::N2.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::N1.C.G((object)3)); T.N = 0; Console.WriteLine(global::N2.B.F("s")); }
  internal new static string /*@x7*/G(long a) => T.L(a, "C.G(long)");
  internal new static string /*@x8*/G(object a) => T.L(a, "C.G(object)") + C.Prv() + (T.N++ < 40 ? global::N1.A.H((object)3) : "");
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(G("s")); T.N = 0; Console.WriteLine(global::N2.B.F("s")); T.N = 0; Console.WriteLine(F((object)3)); T.N = 0; Console.WriteLine(global::N1.A.H((object)3)); T.N = 0; Console.WriteLine(global::N2.B.K); }
  public new static string /*@x9*/G(string a) => T.L(a, "D.G(string)") + (T.N++ < 40 ? global::N1.D.G("s") : "");
  internal new static string /*@x10*/F(object a) => T.L(a, "D.F(object)");
  internal new static string /*@x11*/F(int a) => T.L(a, "D.F(int)") + D.Prv() + (T.N++ < 40 ? global::N2.B.K : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
