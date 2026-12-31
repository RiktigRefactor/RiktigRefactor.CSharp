// ATTACK x1 D --widen-accessibility
// ATTACK x2 C
// ATTACK x3 D
// ATTACK x4 N2.A
// ATTACK x5 B
// ATTACK x6 C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::C.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::C.H(1.5)); }
  public new static string /*@x1*/F(object a) => T.L(a, "A.F(object)") + (T.N++ < 40 ? global::B.K : "");
  internal new static string /*@x2*/G(int a) => T.L(a, "A.G(int)") + (T.N++ < 40 ? global::D.G((short)4) : "");
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.H(1.5)); T.N = 0; Console.WriteLine(global::D.F((object)3)); T.N = 0; Console.WriteLine(global::D.F((object)3)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::C.H(1.5)); }
  public new static int /*@x3*/K => 51;
}
class C : global::B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.A.F((object)3)); T.N = 0; Console.WriteLine(global::N2.A.G(1)); T.N = 0; Console.WriteLine(global::N2.A.G(1)); T.N = 0; Console.WriteLine(K); }
  public new static string /*@x4*/H(double a) => T.L(a, "C.H(double)") + (T.N++ < 40 ? global::C.H(1.5) : "");
}
class D : global::N2.A { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F((object)3)); T.N = 0; Console.WriteLine(global::D.G((short)4)); T.N = 0; Console.WriteLine(global::C.H(1.5)); T.N = 0; Console.WriteLine(global::B.K); T.N = 0; Console.WriteLine(global::D.G((short)4)); }
  internal new static string /*@x5*/G(short a) => T.L(a, "D.G(short)") + (T.N++ < 40 ? global::C.H(1.5) : "");
  public new static string /*@x6*/F(object a) => T.L(a, "D.F(object)") + (T.N++ < 40 ? global::D.F((object)3) : "");
}
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
