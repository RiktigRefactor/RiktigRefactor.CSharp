// ATTACK x1 N2.C
// ATTACK x2 N2.C --widen-accessibility
// ATTACK x3 D --widen-accessibility
// ATTACK x4 D
// ATTACK x5 N2.C --widen-accessibility
// ATTACK x6 N1.B --widen-accessibility
// ATTACK x7 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); T.N = 0; Console.WriteLine(global::N2.A.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); }
  internal new static string /*@x1*/F(string a) => T.L(a, "A.F(string)");
  internal new static string /*@x2*/H(object a) => T.L(a, "A.H(object)") + (T.N++ < 40 ? global::N2.A.H((object)3) : "");
  public new static string /*@x3*/F(double a) => T.L(a, "A.F(double)");
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.H((object)3)); T.N = 0; Console.WriteLine(global::N2.A.F(1.5)); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); T.N = 0; Console.WriteLine(global::N2.A.F(1.5)); }
  internal new static string /*@x4*/F(object a) => T.L(a, "B.F(object)") + B.Prv() + (T.N++ < 40 ? global::N2.A.H((object)3) : "");
  public new static string /*@x5*/H(double a) => T.L(a, "B.H(double)") + (T.N++ < 40 ? global::D.F((object)3) : "");
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F((object)3)); T.N = 0; Console.WriteLine(global::N2.A.H((object)3)); T.N = 0; Console.WriteLine(global::D.F((object)3)); T.N = 0; Console.WriteLine(global::N2.A.H((object)3)); T.N = 0; Console.WriteLine(global::N1.B.H(1.5)); }
  public new static string /*@x6*/G(double a) => T.L(a, "C.G(double)") + C.Prv() + (T.N++ < 40 ? global::N2.A.F(1.5) : "");
} }
class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.F(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G(1.5)); T.N = 0; Console.WriteLine(global::D.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F((object)3)); }
  internal new static string /*@x7*/F(object a) => T.L(a, "D.F(object)");
}
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
