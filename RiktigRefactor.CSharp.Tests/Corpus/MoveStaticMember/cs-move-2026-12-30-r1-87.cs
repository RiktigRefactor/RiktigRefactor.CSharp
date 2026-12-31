// ATTACK x1 N2.D --widen-accessibility
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 C
// ATTACK x4 N2.D --widen-accessibility
// ATTACK x5 A --widen-accessibility
// ATTACK x6 A --widen-accessibility
// ATTACK x7 N2.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.F((short)4)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::C.F((object)3)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::C.F((object)3)); }
  public new static string /*@x1*/H(int a) => T.L(a, "A.H(int)");
}
namespace N2 { class B : global::A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.F((object)3)); T.N = 0; Console.WriteLine(global::C.F((short)4)); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::C.F((object)3)); T.N = 0; Console.WriteLine(global::C.F((object)3)); }
  public new static int /*@x2*/K = 6;
  internal new static string /*@x3*/F(short a) => T.L(a, "B.F(short)");
  internal new static string /*@x4*/G(object a) => T.L(a, "B.G(object)") + (T.N++ < 40 ? global::C.F((object)3) : "");
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.F((short)4)); T.N = 0; Console.WriteLine(global::N2.B.G((object)3)); }
  internal new static string /*@x5*/F(object a) => T.L(a, "C.F(object)") + (T.N++ < 40 ? global::C.F((object)3) : "");
  internal new static string /*@x6*/F(short a) => T.L(a, "C.F(short)");
}
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.F((object)3)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.G((object)3)); T.N = 0; Console.WriteLine(global::N2.B.F((short)4)); }
  internal new static int /*@x7*/K => 53;
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
