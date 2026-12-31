// ATTACK x1 N1.D
// ATTACK x2 N1.D --widen-accessibility
// ATTACK x3 N1.C
// ATTACK x4 N1.C --widen-accessibility
// ATTACK x5 N1.D
// ATTACK x6 B --widen-accessibility
// ATTACK x7 B --widen-accessibility
// ATTACK x8 N2.A
// ATTACK x9 N2.A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.F(1.5)); T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); }
  public new static string /*@x1*/F(double a) => T.L(a, "A.F(double)") + (T.N++ < 40 ? global::N1.C.H("s") : "");
  internal new const int /*@x2*/K = 5;
} }
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N1.D.K); }
  internal new static string /*@x3*/H(int a) => T.L(a, "B.H(int)") + B.Prv() + (T.N++ < 40 ? global::N1.C.G((short)4) : "");
  public new static int /*@x4*/K => 51;
}
namespace N1 { class C : global::N2.A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::B.H(1)); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(H("s")); }
  public new static int /*@x5*/K = 7;
  public new static string /*@x6*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::B.H(1) : "");
  internal new static string /*@x7*/G(short a) => T.L(a, "C.G(short)") + C.Prv();
} }
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N1.C.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::N1.D.H(2L)); T.N = 0; Console.WriteLine(global::N1.D.K); }
  internal new static string /*@x8*/H(long a) => T.L(a, "D.H(long)") + D.Prv();
  internal new static int /*@x9*/K = 8;
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
