// ATTACK x1 D
// ATTACK x2 D --widen-accessibility
// ATTACK x3 D --widen-accessibility
// ATTACK x4 A --widen-accessibility
// ATTACK x5 N2.B
// ATTACK x6 D --widen-accessibility
// ATTACK x7 A
// ATTACK x8 N2.B --widen-accessibility
// ATTACK x9 N2.B --widen-accessibility
// ATTACK x10 A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F("s")); T.N = 0; Console.WriteLine(global::N2.C.K); }
  public new static string /*@x1*/H(double a) => T.L(a, "A.H(double)");
  internal new static string /*@x2*/H(string a) => T.L(a, "A.H(string)") + (T.N++ < 40 ? global::N2.C.F("s") : "");
  internal new static string /*@x3*/F(int a) => T.L(a, "A.F(int)") + (T.N++ < 40 ? global::A.H(1.5) : "");
}
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G((object)3)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); }
  public new static string /*@x4*/H(int a) => T.L(a, "B.H(int)");
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N2.C.K); }
  internal new static string /*@x5*/G(object a) => T.L(a, "C.G(object)") + C.Prv();
  internal new static string /*@x6*/H(object a) => T.L(a, "C.H(object)");
  internal new const int /*@x7*/K = 7;
  internal new static string /*@x8*/F(string a) => T.L(a, "C.F(string)");
} }
class D : global::N2.C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(H((object)3)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::A.H(1.5)); T.N = 0; Console.WriteLine(global::A.H("s")); }
  internal new const int /*@x9*/K = 8;
  public new static string /*@x10*/F(short a) => T.L(a, "D.F(short)");
}
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
