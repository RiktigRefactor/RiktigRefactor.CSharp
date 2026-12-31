// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 N1.C --widen-accessibility
// ATTACK x3 D --widen-accessibility
// ATTACK x4 N1.C --widen-accessibility
// ATTACK x5 D --widen-accessibility
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 A
// ATTACK x8 A --widen-accessibility
// ATTACK x9 N1.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); }
  public new static string /*@x1*/F(short a) => T.L(a, "A.F(short)") + (T.N++ < 40 ? global::A.F((short)4) : "");
}
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G((object)3)); T.N = 0; Console.WriteLine(global::D.G("s")); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); }
  public new static string /*@x2*/H(int a) => T.L(a, "B.H(int)") + (T.N++ < 40 ? global::N1.B.G(2L) : "");
  internal new static string /*@x3*/G(object a) => T.L(a, "B.G(object)");
  internal new static string /*@x4*/G(long a) => T.L(a, "B.G(long)");
} }
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G((object)3)); T.N = 0; Console.WriteLine(global::N1.B.G(2L)); T.N = 0; Console.WriteLine(global::N1.C.G((object)3)); T.N = 0; Console.WriteLine(global::N1.B.H(1)); T.N = 0; Console.WriteLine(global::A.F((short)4)); }
  internal new static string /*@x5*/G(object a) => T.L(a, "C.G(object)");
  internal new static string /*@x6*/H(short a) => T.L(a, "C.H(short)");
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::D.F(2L)); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.C.G((object)3)); }
  internal new static string /*@x7*/G(string a) => T.L(a, "D.G(string)") + D.Prv() + (T.N++ < 40 ? global::N1.B.G(2L) : "");
  internal new static int /*@x8*/K = 8;
  public new static string /*@x9*/F(long a) => T.L(a, "D.F(long)") + (T.N++ < 40 ? global::N1.B.G(2L) : "");
}
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
