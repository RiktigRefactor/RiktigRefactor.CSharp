// ATTACK x1 N2.C --widen-accessibility
// ATTACK x2 N2.C --widen-accessibility
// ATTACK x3 N1.A
// ATTACK x4 N2.B --widen-accessibility
// ATTACK x5 N1.A
// ATTACK x6 N2.B
// ATTACK x7 N2.C
// ATTACK x8 N1.A --widen-accessibility
// ATTACK x9 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F((object)3)); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F("s")); }
  internal new static string /*@x1*/G(int a) => T.L(a, "A.G(int)") + A.Prv();
} }
namespace N2 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.H(2L)); T.N = 0; Console.WriteLine(global::N2.C.F((object)3)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::D.G(1.5)); }
  public new const int /*@x2*/K = 6;
  public new static string /*@x3*/H(int a) => T.L(a, "B.H(int)") + (T.N++ < 40 ? global::N2.C.H(2L) : "");
} }
namespace N2 { class C : global::N1.A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.H(1)); T.N = 0; Console.WriteLine(global::N1.A.G(1)); T.N = 0; Console.WriteLine(global::N2.C.H(2L)); }
  internal new static string /*@x4*/H(long a) => T.L(a, "C.H(long)");
  public new static string /*@x5*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::D.G((object)3) : "");
  public new static string /*@x6*/F(object a) => T.L(a, "C.F(object)") + (T.N++ < 40 ? global::N2.C.H(2L) : "");
} }
class D : global::N2.C { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::N2.B.H(1)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::D.G((object)3)); T.N = 0; Console.WriteLine(G((object)3)); }
  public new static string /*@x7*/G(short a) => T.L(a, "D.G(short)");
  public new static string /*@x8*/G(object a) => T.L(a, "D.G(object)") + D.Prv() + (T.N++ < 40 ? G(1.5) : "");
  internal new static string /*@x9*/G(double a) => T.L(a, "D.G(double)") + (T.N++ < 40 ? G((short)4) : "");
}
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
