// ATTACK x1 C
// ATTACK x2 N2.B --widen-accessibility
// ATTACK x3 C
// ATTACK x4 A --widen-accessibility
// ATTACK x5 N2.D
// ATTACK x6 C
// ATTACK x7 A --widen-accessibility
// ATTACK x8 N2.D
// ATTACK x9 A --widen-accessibility
// ATTACK x10 C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F("s")); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N2.D.F("s")); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::N2.B.F(1)); }
  public new static int /*@x1*/K = 5;
  internal new static string /*@x2*/G(long a) => T.L(a, "A.G(long)");
  internal new static string /*@x3*/H(string a) => T.L(a, "A.H(string)");
}
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.H("s")); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(F(1)); }
  internal new static string /*@x4*/F(int a) => T.L(a, "B.F(int)") + B.Prv() + (T.N++ < 40 ? global::C.H((short)4) : "");
  public new static int /*@x5*/K => 51;
  public new static string /*@x6*/H(string a) => T.L(a, "B.H(string)");
} }
class C : global::A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.H("s")); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::C.H((short)4)); }
  public new static string /*@x7*/G(object a) => T.L(a, "C.G(object)") + (T.N++ < 40 ? global::N2.B.H("s") : "");
  public new static string /*@x8*/G(string a) => T.L(a, "C.G(string)");
  internal new static string /*@x9*/H(short a) => T.L(a, "C.H(short)") + (T.N++ < 40 ? H("s") : "");
}
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F("s")); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::N2.B.H("s")); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::C.H((short)4)); }
  public new static string /*@x10*/F(string a) => T.L(a, "D.F(string)") + (T.N++ < 40 ? global::C.G("s") : "");
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
