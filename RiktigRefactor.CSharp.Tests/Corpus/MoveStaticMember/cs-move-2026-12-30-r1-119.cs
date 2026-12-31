// ATTACK x1 B
// ATTACK x2 N2.D
// ATTACK x3 N2.C --widen-accessibility
// ATTACK x4 N1.A --widen-accessibility
// ATTACK x5 N1.A
// ATTACK x6 N1.A --widen-accessibility
// ATTACK x7 N2.D
// ATTACK x8 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G((object)3)); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::N2.C.H("s")); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F("s")); }
  public new static string /*@x1*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::B.H(2L) : "");
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F("s")); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::N1.A.F("s")); T.N = 0; Console.WriteLine(global::N1.A.F("s")); T.N = 0; Console.WriteLine(global::N2.C.H("s")); }
  public new static string /*@x2*/G(object a) => T.L(a, "B.G(object)");
  internal new static string /*@x3*/H(long a) => T.L(a, "B.H(long)");
}
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N2.C.F((short)4)); T.N = 0; Console.WriteLine(global::N2.C.H(2L)); T.N = 0; Console.WriteLine(global::N2.C.F("s")); }
  public new static string /*@x4*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::N2.D.K : "");
  internal new static string /*@x5*/H(string a) => T.L(a, "C.H(string)");
  public new static string /*@x6*/F(short a) => T.L(a, "C.F(short)") + (T.N++ < 40 ? global::B.H(2L) : "");
  internal new static string /*@x7*/H(long a) => T.L(a, "C.H(long)") + (T.N++ < 40 ? global::N2.C.F("s") : "");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.A.F("s")); T.N = 0; Console.WriteLine(global::N2.C.H(2L)); T.N = 0; Console.WriteLine(global::B.G((object)3)); }
  internal new static int /*@x8*/K => 53;
} }
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
