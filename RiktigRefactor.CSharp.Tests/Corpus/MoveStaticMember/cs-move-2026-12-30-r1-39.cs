// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 N1.C --widen-accessibility
// ATTACK x3 D
// ATTACK x4 A --widen-accessibility
// ATTACK x5 D
// ATTACK x6 A --widen-accessibility
// ATTACK x7 D --widen-accessibility
// ATTACK x8 N1.C
// ATTACK x9 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.F("s")); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.C.K); }
  internal new static string /*@x1*/G(int a) => T.L(a, "A.G(int)");
  internal new static string /*@x2*/H(short a) => T.L(a, "A.H(short)") + (T.N++ < 40 ? global::N1.C.K : "");
  internal new static string /*@x3*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? global::D.F((short)4) : "");
}
namespace N1 { class B : global::A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::A.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); }
  public new static string /*@x4*/F(string a) => T.L(a, "B.F(string)");
} }
namespace N1 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(H((object)3)); T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F("s")); }
  public new static int /*@x5*/K = 7;
  public new static string /*@x6*/H(object a) => T.L(a, "C.H(object)") + (T.N++ < 40 ? global::N1.B.F("s") : "");
  internal new static string /*@x7*/F(string a) => T.L(a, "C.F(string)");
} }
class D : global::N1.B { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H((object)3)); T.N = 0; Console.WriteLine(global::A.H((short)4)); T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::A.G(1)); }
  public new static string /*@x8*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? global::A.F((object)3) : "");
  public new static string /*@x9*/F(short a) => T.L(a, "D.F(short)") + D.Prv() + (T.N++ < 40 ? global::A.H((short)4) : "");
}
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
