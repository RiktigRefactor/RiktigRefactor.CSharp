// ATTACK x1 N1.D --widen-accessibility
// ATTACK x2 N1.D --widen-accessibility
// ATTACK x3 N1.C
// ATTACK x4 N1.D
// ATTACK x5 N1.A
// ATTACK x6 N1.A --widen-accessibility
// ATTACK x7 N1.C
// ATTACK x8 B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.D.G(1.5)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::B.H(1)); }
  public new static string /*@x1*/G(string a) => T.L(a, "A.G(string)") + A.Prv() + (T.N++ < 40 ? global::N1.A.G("s") : "");
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::B.H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.G(1.5)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(H((short)4)); }
  public new const int /*@x2*/K = 6;
  internal new static string /*@x3*/H(short a) => T.L(a, "B.H(short)");
  internal new static string /*@x4*/H(int a) => T.L(a, "B.H(int)");
}
namespace N1 { class C : global::B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.H((short)4)); T.N = 0; Console.WriteLine(global::N1.A.G("s")); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.A.G("s")); T.N = 0; Console.WriteLine(global::B.H(1)); }
  internal new static string /*@x5*/F(short a) => T.L(a, "C.F(short)");
  internal new static string /*@x6*/H(double a) => T.L(a, "C.H(double)") + C.Prv() + (T.N++ < 40 ? global::N1.D.G("s") : "");
} }
namespace N1 { class D : global::B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G("s")); T.N = 0; Console.WriteLine(global::B.H(1)); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.A.G("s")); T.N = 0; Console.WriteLine(H(1)); }
  public new static string /*@x7*/G(double a) => T.L(a, "D.G(double)") + D.Prv() + (T.N++ < 40 ? global::N1.C.F((short)4) : "");
  internal new static string /*@x8*/G(string a) => T.L(a, "D.G(string)") + D.Prv();
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
