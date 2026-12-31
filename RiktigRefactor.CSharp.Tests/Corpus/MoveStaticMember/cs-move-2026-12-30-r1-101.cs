// ATTACK x1 N2.C --widen-accessibility
// ATTACK x2 N2.C
// ATTACK x3 B
// ATTACK x4 B --widen-accessibility
// ATTACK x5 N2.A --widen-accessibility
// ATTACK x6 N2.A
// ATTACK x7 N2.C
// ATTACK x8 N1.D
// ATTACK x9 N2.A --widen-accessibility
// ATTACK x10 N2.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N1.D.F((short)4)); T.N = 0; Console.WriteLine(global::B.G("s")); T.N = 0; Console.WriteLine(G(2L)); }
  internal new static string /*@x1*/G(object a) => T.L(a, "A.G(object)") + A.Prv();
  internal new static int /*@x2*/K = 5;
  internal new static string /*@x3*/G(long a) => T.L(a, "A.G(long)") + (T.N++ < 40 ? global::B.G("s") : "");
  public new static string /*@x4*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::B.H(2L) : "");
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.A.F("s")); T.N = 0; Console.WriteLine(global::N2.A.F("s")); }
  internal new static string /*@x5*/G(string a) => T.L(a, "B.G(string)") + B.Prv();
  public new static string /*@x6*/H(long a) => T.L(a, "B.H(long)");
  internal new const int /*@x7*/K = 6;
}
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.H(2L)); T.N = 0; Console.WriteLine(global::N2.A.G(2L)); T.N = 0; Console.WriteLine(global::B.H(2L)); T.N = 0; Console.WriteLine(global::N2.A.G((object)3)); T.N = 0; Console.WriteLine(global::N2.A.K); }
  public new static int /*@x8*/K = 7;
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.G(2L)); T.N = 0; Console.WriteLine(global::B.H(2L)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.A.F("s")); T.N = 0; Console.WriteLine(global::B.H(2L)); }
  public new static string /*@x9*/F(short a) => T.L(a, "D.F(short)") + D.Prv() + (T.N++ < 40 ? global::B.K : "");
  internal new static string /*@x10*/H(short a) => T.L(a, "D.H(short)") + D.Prv();
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
