// ATTACK x1 B --widen-accessibility
// ATTACK x2 N1.A --widen-accessibility
// ATTACK x3 B --widen-accessibility
// ATTACK x4 D
// ATTACK x5 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); }
  public new static int /*@x1*/K = 5;
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::D.G((object)3)); }
  internal new static int /*@x2*/K = 6;
}
namespace N2 { class C : global::N1.A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(F(1.5)); }
  internal new static string /*@x3*/H(short a) => T.L(a, "C.H(short)");
  internal new static string /*@x4*/F(double a) => T.L(a, "C.F(double)") + C.Prv() + (T.N++ < 40 ? global::D.G((object)3) : "");
} }
class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::N1.A.K); T.N = 0; Console.WriteLine(global::N2.C.F(1.5)); }
  public new static string /*@x5*/G(object a) => T.L(a, "D.G(object)") + (T.N++ < 40 ? global::N1.A.K : "");
}
class M { static void Main() { global::N1.A.Run(); global::B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
