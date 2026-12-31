// ATTACK x1 N1.D
// ATTACK x2 N1.D
// ATTACK x3 N1.D
// ATTACK x4 N1.A --widen-accessibility
// ATTACK x5 C
// ATTACK x6 N1.D
// ATTACK x7 N1.B
// ATTACK x8 N1.D --widen-accessibility
// ATTACK x9 C --widen-accessibility
// ATTACK x10 C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G((object)3)); T.N = 0; Console.WriteLine(global::C.H(1.5)); T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.B.F((short)4)); T.N = 0; Console.WriteLine(global::C.K); }
  public new static string /*@x1*/G(double a) => T.L(a, "A.G(double)");
  internal new static string /*@x2*/G(object a) => T.L(a, "A.G(object)");
  public new static string /*@x3*/G(int a) => T.L(a, "A.G(int)") + A.Prv();
} }
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); T.N = 0; Console.WriteLine(G((object)3)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.A.G((object)3)); }
  public new static string /*@x4*/G(object a) => T.L(a, "B.G(object)");
  internal new static string /*@x5*/F(short a) => T.L(a, "B.F(short)");
} }
class C : global::N1.A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.A.G((object)3)); T.N = 0; Console.WriteLine(G((object)3)); T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(H(1.5)); }
  internal new const int /*@x6*/K = 7;
  internal new static string /*@x7*/H(string a) => T.L(a, "C.H(string)") + C.Prv() + (T.N++ < 40 ? G(1) : "");
  internal new static string /*@x8*/H(double a) => T.L(a, "C.H(double)") + (T.N++ < 40 ? G(1) : "");
}
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); T.N = 0; Console.WriteLine(global::C.H("s")); T.N = 0; Console.WriteLine(global::N1.B.F((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F((short)4)); T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); }
  internal new static int /*@x9*/K => 53;
  public new static string /*@x10*/H(int a) => T.L(a, "D.H(int)");
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
