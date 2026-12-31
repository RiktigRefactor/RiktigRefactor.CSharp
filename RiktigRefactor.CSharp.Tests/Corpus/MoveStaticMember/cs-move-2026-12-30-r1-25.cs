// ATTACK x1 B
// ATTACK x2 C --widen-accessibility
// ATTACK x3 C
// ATTACK x4 N1.A --widen-accessibility
// ATTACK x5 N1.A
// ATTACK x6 N1.A
// ATTACK x7 B --widen-accessibility
// ATTACK x8 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.H(1.5)); T.N = 0; Console.WriteLine(global::B.H(2L)); T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::B.H(1.5)); T.N = 0; Console.WriteLine(global::C.F(1.5)); }
  public new static string /*@x1*/F(double a) => T.L(a, "A.F(double)") + A.Prv();
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::B.H(1.5)); T.N = 0; Console.WriteLine(global::C.F(1.5)); T.N = 0; Console.WriteLine(global::B.H(2L)); T.N = 0; Console.WriteLine(H(1.5)); }
  internal new static string /*@x2*/H(long a) => T.L(a, "B.H(long)");
  internal new static string /*@x3*/H(double a) => T.L(a, "B.H(double)") + B.Prv() + (T.N++ < 40 ? global::C.H(2L) : "");
}
class C : global::N1.A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::C.F((short)4)); T.N = 0; Console.WriteLine(global::B.H(2L)); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::C.H("s")); }
  public new static string /*@x4*/F(short a) => T.L(a, "C.F(short)");
  public new static string /*@x5*/F(double a) => T.L(a, "C.F(double)") + C.Prv();
  public new static string /*@x6*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::N1.D.K : "");
  internal new static string /*@x7*/H(long a) => T.L(a, "C.H(long)") + (T.N++ < 40 ? global::C.H(2L) : "");
}
namespace N1 { class D : global::C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::B.H(1.5)); T.N = 0; Console.WriteLine(F(1.5)); }
  internal new const int /*@x8*/K = 8;
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
