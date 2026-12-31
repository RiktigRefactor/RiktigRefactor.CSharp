// ATTACK x1 N2.D --widen-accessibility
// ATTACK x2 B
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 A
// ATTACK x5 N2.D --widen-accessibility
// ATTACK x6 N2.D --widen-accessibility
// ATTACK x7 B --widen-accessibility
// ATTACK x8 B --widen-accessibility
// ATTACK x9 B --widen-accessibility
// ATTACK x10 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); T.N = 0; Console.WriteLine(global::B.H((object)3)); T.N = 0; Console.WriteLine(F((object)3)); }
  internal new static string /*@x1*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? F((object)3) : "");
  internal new static int /*@x2*/K = 5;
}
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::B.H((object)3)); T.N = 0; Console.WriteLine(global::N2.D.H("s")); T.N = 0; Console.WriteLine(global::N2.C.K); }
  public new static int /*@x3*/K = 6;
  internal new static string /*@x4*/G(long a) => T.L(a, "B.G(long)");
  internal new static string /*@x5*/H(object a) => T.L(a, "B.H(object)") + B.Prv();
}
namespace N2 { class C : global::B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H("s")); T.N = 0; Console.WriteLine(global::B.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); }
  public new static string /*@x6*/H(short a) => T.L(a, "C.H(short)");
  internal new static int /*@x7*/K => 52;
} }
namespace N2 { class D : global::B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::B.G(2L)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N2.D.H("s")); T.N = 0; Console.WriteLine(global::N2.D.H((short)4)); }
  public new const int /*@x8*/K = 8;
  public new static string /*@x9*/H(string a) => T.L(a, "D.H(string)") + (T.N++ < 40 ? global::B.H((object)3) : "");
  internal new static string /*@x10*/H(short a) => T.L(a, "D.H(short)") + (T.N++ < 40 ? global::N2.D.K : "");
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
