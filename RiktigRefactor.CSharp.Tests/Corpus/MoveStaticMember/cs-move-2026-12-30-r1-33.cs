// ATTACK x1 B
// ATTACK x2 D --widen-accessibility
// ATTACK x3 N2.C
// ATTACK x4 D
// ATTACK x5 N2.A
// ATTACK x6 N2.C --widen-accessibility
// ATTACK x7 B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.H((short)4)); T.N = 0; Console.WriteLine(global::B.H("s")); }
  internal new static string /*@x1*/H(short a) => T.L(a, "A.H(short)") + (T.N++ < 40 ? global::B.H("s") : "");
  internal new static int /*@x2*/K = 5;
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); T.N = 0; Console.WriteLine(global::D.H((object)3)); T.N = 0; Console.WriteLine(H("s")); T.N = 0; Console.WriteLine(global::N2.A.K); }
  public new static string /*@x3*/H(string a) => T.L(a, "B.H(string)");
}
namespace N2 { class C : global::B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.H("s")); T.N = 0; Console.WriteLine(H(1.5)); T.N = 0; Console.WriteLine(global::B.H("s")); T.N = 0; Console.WriteLine(global::D.H((object)3)); T.N = 0; Console.WriteLine(global::D.H((object)3)); }
  public new static int /*@x4*/K => 52;
  public new static string /*@x5*/H(double a) => T.L(a, "C.H(double)") + C.Prv() + (T.N++ < 40 ? H("s") : "");
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.H(1.5)); T.N = 0; Console.WriteLine(global::D.H((object)3)); T.N = 0; Console.WriteLine(F(1)); T.N = 0; Console.WriteLine(global::N2.A.H((short)4)); T.N = 0; Console.WriteLine(global::N2.A.H((short)4)); }
  internal new static string /*@x6*/F(int a) => T.L(a, "D.F(int)");
  internal new static string /*@x7*/H(object a) => T.L(a, "D.H(object)") + (T.N++ < 40 ? global::D.H((object)3) : "");
}
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
