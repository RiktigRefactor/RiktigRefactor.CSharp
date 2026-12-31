// ATTACK x1 N1.B
// ATTACK x2 N1.B
// ATTACK x3 N1.D
// ATTACK x4 A --widen-accessibility
// ATTACK x5 N1.B --widen-accessibility
// ATTACK x6 A --widen-accessibility
// ATTACK x7 N1.B
// ATTACK x8 C
// ATTACK x9 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.H("s")); }
  public new static string /*@x1*/G(short a) => T.L(a, "A.G(short)") + (T.N++ < 40 ? G((short)4) : "");
  internal new static string /*@x2*/F(short a) => T.L(a, "A.F(short)");
}
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.D.H("s")); T.N = 0; Console.WriteLine(global::N1.D.H("s")); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.D.H("s")); }
  public new static string /*@x3*/G(long a) => T.L(a, "B.G(long)") + (T.N++ < 40 ? global::C.K : "");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G(2L)); T.N = 0; Console.WriteLine(global::A.G((short)4)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); }
  internal new static int /*@x4*/K => 52;
  internal new static string /*@x5*/F(int a) => T.L(a, "C.F(int)") + (T.N++ < 40 ? global::C.K : "");
  public new static string /*@x6*/F(string a) => T.L(a, "C.F(string)");
  public new static string /*@x7*/H(long a) => T.L(a, "C.H(long)");
}
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.D.H("s")); T.N = 0; Console.WriteLine(global::N1.D.H("s")); T.N = 0; Console.WriteLine(global::A.F((short)4)); }
  internal new static string /*@x8*/H(string a) => T.L(a, "D.H(string)");
  internal new static string /*@x9*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? global::A.G((short)4) : "");
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
