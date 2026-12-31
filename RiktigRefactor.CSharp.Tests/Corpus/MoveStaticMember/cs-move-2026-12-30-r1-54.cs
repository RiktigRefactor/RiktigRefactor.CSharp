// ATTACK x1 N1.B
// ATTACK x2 N2.C
// ATTACK x3 A
// ATTACK x4 N1.B --widen-accessibility
// ATTACK x5 N1.B --widen-accessibility
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 A --widen-accessibility
// ATTACK x8 N2.C --widen-accessibility
// ATTACK x9 A
// ATTACK x10 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N1.D.H(1)); T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); }
  public new static string /*@x1*/G(int a) => T.L(a, "A.G(int)") + (T.N++ < 40 ? global::N2.C.K : "");
  internal new static int /*@x2*/K = 5;
}
namespace N1 { class B : global::A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N2.C.H((object)3)); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::A.K); }
  public new static string /*@x3*/H(double a) => T.L(a, "B.H(double)");
} }
namespace N2 { class C : global::A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::A.G(1)); }
  internal new static int /*@x4*/K => 52;
  public new static string /*@x5*/G(int a) => T.L(a, "C.G(int)");
  public new static string /*@x6*/H(object a) => T.L(a, "C.H(object)") + (T.N++ < 40 ? global::A.G(1) : "");
} }
namespace N1 { class D : global::N2.C { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N1.D.F((object)3)); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(H((object)3)); T.N = 0; Console.WriteLine(global::N2.C.K); }
  public new static string /*@x7*/F(string a) => T.L(a, "D.F(string)");
  internal new static string /*@x8*/F(object a) => T.L(a, "D.F(object)");
  internal new static string /*@x9*/H(int a) => T.L(a, "D.H(int)") + (T.N++ < 40 ? global::N2.C.H((object)3) : "");
  public new static string /*@x10*/G(short a) => T.L(a, "D.G(short)");
} }
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
