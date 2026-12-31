// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 N1.B
// ATTACK x3 N1.B --widen-accessibility
// ATTACK x4 N2.C --widen-accessibility
// ATTACK x5 A
// ATTACK x6 N1.D
// ATTACK x7 N1.B --widen-accessibility
// ATTACK x8 A
// ATTACK x9 N1.B
// ATTACK x10 N1.B
// ATTACK x11 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.D.F("s")); }
  internal new static string /*@x1*/G(double a) => T.L(a, "A.G(double)") + A.Prv() + (T.N++ < 40 ? K : "");
  public new static string /*@x2*/G(int a) => T.L(a, "A.G(int)");
  public new static string /*@x3*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? global::N2.C.F((short)4) : "");
  internal new const int /*@x4*/K = 5;
}
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::N1.D.F(1)); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.D.F(1)); }
  public new static string /*@x5*/G(short a) => T.L(a, "B.G(short)") + (T.N++ < 40 ? global::N2.C.F((short)4) : "");
  internal new static string /*@x6*/F(string a) => T.L(a, "B.F(string)") + (T.N++ < 40 ? global::A.F((object)3) : "");
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.D.F("s")); T.N = 0; Console.WriteLine(global::N1.D.F(1)); T.N = 0; Console.WriteLine(K); }
  internal new static int /*@x7*/K = 7;
  public new static string /*@x8*/F(short a) => T.L(a, "C.F(short)");
  public new static string /*@x9*/H(int a) => T.L(a, "C.H(int)");
} }
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); }
  public new static string /*@x10*/F(int a) => T.L(a, "D.F(int)") + (T.N++ < 40 ? global::A.K : "");
  internal new static string /*@x11*/F(string a) => T.L(a, "D.F(string)") + (T.N++ < 40 ? global::N1.B.G((short)4) : "");
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
