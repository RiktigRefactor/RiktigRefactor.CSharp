// ATTACK x1 N2.B
// ATTACK x2 N2.B
// ATTACK x3 N2.B --widen-accessibility
// ATTACK x4 C --widen-accessibility
// ATTACK x5 N2.B
// ATTACK x6 N1.D --widen-accessibility
// ATTACK x7 N1.D
// ATTACK x8 N1.D
// ATTACK x9 C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N2.B.G(1)); }
  internal new static int /*@x1*/K = 5;
  public new static string /*@x2*/H(string a) => T.L(a, "A.H(string)");
  public new static string /*@x3*/H(object a) => T.L(a, "A.H(object)") + (T.N++ < 40 ? global::C.H("s") : "");
}
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::C.F(1)); T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::C.G(1)); T.N = 0; Console.WriteLine(global::A.K); }
  internal new static string /*@x4*/G(int a) => T.L(a, "B.G(int)");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::C.F(1)); T.N = 0; Console.WriteLine(global::A.H((object)3)); }
  internal new static string /*@x5*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::N1.D.H(2L) : "");
  public new static string /*@x6*/F(long a) => T.L(a, "C.F(long)") + (T.N++ < 40 ? global::A.H("s") : "");
  public new static string /*@x7*/G(int a) => T.L(a, "C.G(int)");
  internal new static string /*@x8*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::C.H("s") : "");
}
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.H("s")); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::C.F(2L)); T.N = 0; Console.WriteLine(global::C.H("s")); T.N = 0; Console.WriteLine(global::A.K); }
  internal new static string /*@x9*/H(long a) => T.L(a, "D.H(long)");
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
