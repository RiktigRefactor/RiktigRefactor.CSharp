// ATTACK x1 N1.D
// ATTACK x2 N1.D --widen-accessibility
// ATTACK x3 N2.C --widen-accessibility
// ATTACK x4 N2.B --widen-accessibility
// ATTACK x5 N1.D
// ATTACK x6 N1.D
// ATTACK x7 N1.D
// ATTACK x8 N2.B
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.F(2L)); T.N = 0; Console.WriteLine(global::N1.D.H("s")); T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); }
  internal new const int /*@x1*/K = 5;
  internal new static string /*@x2*/G(int a) => T.L(a, "A.G(int)") + (T.N++ < 40 ? global::A.G(1) : "");
}
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N1.D.H("s")); T.N = 0; Console.WriteLine(global::N2.C.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); }
  public new static string /*@x3*/G(double a) => T.L(a, "B.G(double)");
} }
namespace N2 { class C : global::N2.B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H("s")); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); T.N = 0; Console.WriteLine(global::N1.D.H("s")); T.N = 0; Console.WriteLine(global::N2.C.G("s")); }
  internal new static string /*@x4*/G(short a) => T.L(a, "C.G(short)");
  internal new static string /*@x5*/G(string a) => T.L(a, "C.G(string)") + C.Prv();
  internal new static int /*@x6*/K = 7;
  internal new static string /*@x7*/F(long a) => T.L(a, "C.F(long)");
} }
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.F(2L)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(global::A.G(1)); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); }
  internal new static string /*@x8*/H(string a) => T.L(a, "D.H(string)");
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
