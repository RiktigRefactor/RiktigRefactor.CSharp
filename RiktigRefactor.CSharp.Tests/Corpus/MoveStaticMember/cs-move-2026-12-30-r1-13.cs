// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 N2.C --widen-accessibility
// ATTACK x4 N1.A --widen-accessibility
// ATTACK x5 N1.A --widen-accessibility
// ATTACK x6 N1.A
// ATTACK x7 N1.B --widen-accessibility
// ATTACK x8 N1.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F("s")); }
  internal new static string /*@x1*/G(short a) => T.L(a, "A.G(short)");
  internal new static string /*@x2*/G(long a) => T.L(a, "A.G(long)");
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.G(2L)); }
  internal new static string /*@x3*/G(short a) => T.L(a, "B.G(short)") + (T.N++ < 40 ? global::N2.D.K : "");
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G((short)4)); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); }
  public new static string /*@x4*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::N2.C.G((short)4) : "");
  public new static string /*@x5*/G(short a) => T.L(a, "C.G(short)");
  internal new static string /*@x6*/F(object a) => T.L(a, "C.F(object)") + (T.N++ < 40 ? global::N2.D.F((object)3) : "");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); }
  internal new static string /*@x7*/F(object a) => T.L(a, "D.F(object)");
  internal new static int /*@x8*/K = 8;
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
