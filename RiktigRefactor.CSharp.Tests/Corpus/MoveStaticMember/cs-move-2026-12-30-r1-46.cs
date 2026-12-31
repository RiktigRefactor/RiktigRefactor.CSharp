// ATTACK x1 C
// ATTACK x2 C --widen-accessibility
// ATTACK x3 A
// ATTACK x4 N2.D
// ATTACK x5 A
// ATTACK x6 A
// ATTACK x7 A --widen-accessibility
// ATTACK x8 A --widen-accessibility
// ATTACK x9 N1.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::C.F("s")); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::C.K); }
  public new static string /*@x1*/F(int a) => T.L(a, "A.F(int)");
  public new static string /*@x2*/F(object a) => T.L(a, "A.F(object)");
}
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::A.F(1)); T.N = 0; Console.WriteLine(global::N2.D.G((object)3)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N2.D.K); }
  internal new static string /*@x3*/F(long a) => T.L(a, "B.F(long)") + B.Prv() + (T.N++ < 40 ? global::N2.D.G((object)3) : "");
} }
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F(1)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::A.F(1)); T.N = 0; Console.WriteLine(global::N2.D.K); }
  public new static string /*@x4*/H(short a) => T.L(a, "C.H(short)") + C.Prv();
  public new static string /*@x5*/F(string a) => T.L(a, "C.F(string)");
  public new const int /*@x6*/K = 7;
}
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::A.F(1)); T.N = 0; Console.WriteLine(global::C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); }
  public new static int /*@x7*/K = 8;
  internal new static string /*@x8*/F(string a) => T.L(a, "D.F(string)") + D.Prv() + (T.N++ < 40 ? global::C.F("s") : "");
  internal new static string /*@x9*/G(object a) => T.L(a, "D.G(object)") + (T.N++ < 40 ? global::A.F((object)3) : "");
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
