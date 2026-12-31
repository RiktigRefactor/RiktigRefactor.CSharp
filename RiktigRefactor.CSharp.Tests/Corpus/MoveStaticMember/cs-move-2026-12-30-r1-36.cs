// ATTACK x1 C
// ATTACK x2 C
// ATTACK x3 C
// ATTACK x4 C
// ATTACK x5 N1.A
// ATTACK x6 N1.A --widen-accessibility
// ATTACK x7 B
// ATTACK x8 C --widen-accessibility
// ATTACK x9 N1.A
// ATTACK x10 B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::B.G(1)); T.N = 0; Console.WriteLine(global::B.G(1)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::B.G(1)); }
  internal new static string /*@x1*/H(double a) => T.L(a, "A.H(double)");
  public new static string /*@x2*/F(double a) => T.L(a, "A.F(double)");
  public new static int /*@x3*/K = 5;
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::B.G(1)); T.N = 0; Console.WriteLine(global::N1.A.H(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); }
  public new static int /*@x4*/K = 6;
  public new static string /*@x5*/G(int a) => T.L(a, "B.G(int)");
}
class C : global::B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::C.H(2L)); T.N = 0; Console.WriteLine(global::N1.D.G(1)); }
  internal new static string /*@x6*/H(long a) => T.L(a, "C.H(long)");
  public new static int /*@x7*/K => 52;
}
namespace N1 { class D : global::B { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::C.H(2L)); T.N = 0; Console.WriteLine(global::N1.A.F(1.5)); }
  public new static string /*@x8*/G(int a) => T.L(a, "D.G(int)");
  public new const int /*@x9*/K = 8;
  internal new static string /*@x10*/G(string a) => T.L(a, "D.G(string)");
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
