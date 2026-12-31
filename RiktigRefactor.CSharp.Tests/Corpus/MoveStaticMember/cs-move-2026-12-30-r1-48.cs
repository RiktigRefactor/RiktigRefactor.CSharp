// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 C
// ATTACK x3 N2.A --widen-accessibility
// ATTACK x4 N2.A
// ATTACK x5 N2.A
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 N2.A --widen-accessibility
// ATTACK x8 N2.A --widen-accessibility
// ATTACK x9 C --widen-accessibility
// ATTACK x10 N2.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H(1)); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N2.D.H(1)); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); }
  internal new static string /*@x1*/G(short a) => T.L(a, "A.G(short)");
  internal new static string /*@x2*/F(string a) => T.L(a, "A.F(string)") + A.Prv() + (T.N++ < 40 ? global::N2.D.H(1) : "");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H(1)); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N2.A.F("s")); T.N = 0; Console.WriteLine(G("s")); }
  internal new static string /*@x3*/G(double a) => T.L(a, "B.G(double)");
  internal new static string /*@x4*/G(string a) => T.L(a, "B.G(string)");
} }
class C : global::N1.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H(1)); T.N = 0; Console.WriteLine(global::C.F(1)); T.N = 0; Console.WriteLine(global::N1.B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.H(1)); }
  internal new static string /*@x5*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::N2.D.H(1) : "");
  internal new const int /*@x6*/K = 7;
}
namespace N2 { class D : global::C { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(H((object)3)); T.N = 0; Console.WriteLine(H(1)); T.N = 0; Console.WriteLine(global::N2.A.F("s")); T.N = 0; Console.WriteLine(global::N2.A.F("s")); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); }
  public new static string /*@x7*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? H(1) : "");
  internal new static string /*@x8*/F(short a) => T.L(a, "D.F(short)");
  public new static string /*@x9*/H(object a) => T.L(a, "D.H(object)") + (T.N++ < 40 ? global::N2.A.F("s") : "");
  internal new static string /*@x10*/H(int a) => T.L(a, "D.H(int)");
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
