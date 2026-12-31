// ATTACK x1 N1.B
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 N1.B
// ATTACK x4 N2.A --widen-accessibility
// ATTACK x5 N2.D
// ATTACK x6 N2.A --widen-accessibility
// ATTACK x7 N2.D --widen-accessibility
// ATTACK x8 N2.D --widen-accessibility
// ATTACK x9 N1.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(F((object)3)); T.N = 0; Console.WriteLine(global::C.F((object)3)); T.N = 0; Console.WriteLine(global::N2.A.F(1.5)); T.N = 0; Console.WriteLine(global::C.H((short)4)); }
  internal new static string /*@x1*/H(short a) => T.L(a, "A.H(short)") + A.Prv() + (T.N++ < 40 ? global::N2.A.F((object)3) : "");
  internal new static string /*@x2*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? global::C.G((object)3) : "");
  internal new static string /*@x3*/F(double a) => T.L(a, "A.F(double)") + A.Prv() + (T.N++ < 40 ? global::N1.B.F((short)4) : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); }
  public new static string /*@x4*/F(short a) => T.L(a, "B.F(short)") + (T.N++ < 40 ? global::N2.A.F((object)3) : "");
} }
class C : global::N2.A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F((short)4)); T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); T.N = 0; Console.WriteLine(G((object)3)); }
  public new static string /*@x5*/H(short a) => T.L(a, "C.H(short)");
  public new static string /*@x6*/F(object a) => T.L(a, "C.F(object)");
  public new const int /*@x7*/K = 7;
  internal new static string /*@x8*/G(object a) => T.L(a, "C.G(object)") + C.Prv();
}
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(G((object)3)); T.N = 0; Console.WriteLine(global::N2.A.H((short)4)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::C.H((short)4)); }
  public new static string /*@x9*/G(object a) => T.L(a, "D.G(object)");
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
