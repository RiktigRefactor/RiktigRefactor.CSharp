// ATTACK x1 C
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 N2.A
// ATTACK x5 N1.B --widen-accessibility
// ATTACK x6 N2.D --widen-accessibility
// ATTACK x7 N2.D --widen-accessibility
// ATTACK x8 N1.B --widen-accessibility
// ATTACK x9 C --widen-accessibility
// ATTACK x10 N2.A
// ATTACK x11 C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.G("s")); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); T.N = 0; Console.WriteLine(global::N2.A.G("s")); T.N = 0; Console.WriteLine(global::C.H("s")); T.N = 0; Console.WriteLine(global::N1.B.H((short)4)); }
  public new static string /*@x1*/G(string a) => T.L(a, "A.G(string)");
} }
namespace N1 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.G("s")); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N2.A.G("s")); T.N = 0; Console.WriteLine(global::N2.A.G("s")); }
  internal new static int /*@x2*/K => 51;
  internal new static string /*@x3*/H(short a) => T.L(a, "B.H(short)") + (T.N++ < 40 ? global::N1.B.H((short)4) : "");
  internal new static string /*@x4*/G(short a) => T.L(a, "B.G(short)");
} }
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); }
  public new static string /*@x5*/H(short a) => T.L(a, "C.H(short)");
  internal new const int /*@x6*/K = 7;
  public new static string /*@x7*/G(object a) => T.L(a, "C.G(object)") + C.Prv();
  public new static string /*@x8*/H(string a) => T.L(a, "C.H(string)") + C.Prv() + (T.N++ < 40 ? global::N2.D.F((object)3) : "");
}
namespace N2 { class D : global::N1.B { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(global::N2.D.F((object)3)); T.N = 0; Console.WriteLine(global::C.H((short)4)); }
  internal new static string /*@x9*/F(object a) => T.L(a, "D.F(object)") + D.Prv();
  public new static string /*@x10*/H(object a) => T.L(a, "D.H(object)") + D.Prv() + (T.N++ < 40 ? global::C.H((short)4) : "");
  public new static string /*@x11*/G(long a) => T.L(a, "D.G(long)");
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
