// ATTACK x1 D --widen-accessibility
// ATTACK x2 B --widen-accessibility
// ATTACK x3 D --widen-accessibility
// ATTACK x4 C --widen-accessibility
// ATTACK x5 N2.A --widen-accessibility
// ATTACK x6 B --widen-accessibility
// ATTACK x7 B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::B.G(2L)); T.N = 0; Console.WriteLine(global::B.G(2L)); }
  public new static string /*@x1*/H(double a) => T.L(a, "A.H(double)") + A.Prv() + (T.N++ < 40 ? global::N2.A.K : "");
  public new static int /*@x2*/K = 5;
} }
class B : global::N2.A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::C.F(1)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::D.H((short)4)); T.N = 0; Console.WriteLine(H(2L)); }
  internal new static string /*@x3*/G(long a) => T.L(a, "B.G(long)") + (T.N++ < 40 ? global::N2.A.H(1.5) : "");
  public new static string /*@x4*/H(long a) => T.L(a, "B.H(long)");
}
class C : global::B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::B.H(2L)); T.N = 0; Console.WriteLine(global::D.H((short)4)); }
  public new static string /*@x5*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::C.K : "");
  internal new static int /*@x6*/K => 52;
}
class D : global::C { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.H(2L)); T.N = 0; Console.WriteLine(global::C.F(1)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.H(1.5)); }
  internal new static string /*@x7*/H(short a) => T.L(a, "D.H(short)") + (T.N++ < 40 ? global::N2.A.H(1.5) : "");
}
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
