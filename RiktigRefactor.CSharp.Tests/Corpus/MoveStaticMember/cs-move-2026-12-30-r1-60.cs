// ATTACK x1 D
// ATTACK x2 N1.A --widen-accessibility
// ATTACK x3 N1.A
// ATTACK x4 N1.A
// ATTACK x5 N1.A
// ATTACK x6 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.K); }
  public new static string /*@x1*/F(short a) => T.L(a, "A.F(short)") + A.Prv();
} }
namespace N1 { class B : global::N1.A { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N1.B.G("s")); }
  public new static string /*@x2*/G(string a) => T.L(a, "B.G(string)") + B.Prv() + (T.N++ < 40 ? global::D.G(1.5) : "");
  public new static string /*@x3*/F(long a) => T.L(a, "B.F(long)") + (T.N++ < 40 ? global::N1.A.F((short)4) : "");
} }
namespace N2 { class C : global::N1.A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(global::D.G(1.5)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); }
  public new const int /*@x4*/K = 7;
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::D.H(1.5)); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::N2.C.K); }
  internal new static string /*@x5*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? global::D.G(1.5) : "");
  internal new static string /*@x6*/G(double a) => T.L(a, "D.G(double)");
}
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
