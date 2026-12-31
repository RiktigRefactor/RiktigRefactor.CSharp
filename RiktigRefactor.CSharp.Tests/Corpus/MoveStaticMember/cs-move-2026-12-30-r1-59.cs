// ATTACK x1 B
// ATTACK x2 N1.D
// ATTACK x3 N1.D
// ATTACK x4 N2.C
// ATTACK x5 A --widen-accessibility
// ATTACK x6 B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); T.N = 0; Console.WriteLine(global::B.G(1.5)); T.N = 0; Console.WriteLine(global::B.G(1.5)); }
  public new static int /*@x1*/K = 5;
}
class B : global::A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(G(1.5)); T.N = 0; Console.WriteLine(global::B.H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); }
  public new static string /*@x2*/G(short a) => T.L(a, "B.G(short)") + B.Prv();
  internal new static string /*@x3*/H(short a) => T.L(a, "B.H(short)") + (T.N++ < 40 ? global::A.K : "");
  internal new static string /*@x4*/G(double a) => T.L(a, "B.G(double)") + (T.N++ < 40 ? global::B.H((short)4) : "");
}
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G(1.5)); T.N = 0; Console.WriteLine(global::B.G((short)4)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); T.N = 0; Console.WriteLine(global::B.H((short)4)); }
  internal new static string /*@x5*/F(object a) => T.L(a, "C.F(object)");
} }
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F((object)3)); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); T.N = 0; Console.WriteLine(global::B.G(1.5)); T.N = 0; Console.WriteLine(global::N1.D.H((object)3)); }
  public new static string /*@x6*/H(object a) => T.L(a, "D.H(object)") + (T.N++ < 40 ? global::N1.D.H((object)3) : "");
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
