// ATTACK x1 D
// ATTACK x2 N2.C
// ATTACK x3 N2.C --widen-accessibility
// ATTACK x4 N2.B --widen-accessibility
// ATTACK x5 A
// ATTACK x6 N2.C --widen-accessibility
// ATTACK x7 D --widen-accessibility
// ATTACK x8 D
// ATTACK x9 N2.C
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.G((short)4)); T.N = 0; Console.WriteLine(global::N2.C.H(2L)); T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::N2.B.G((short)4)); }
  public new static string /*@x1*/G(short a) => T.L(a, "A.G(short)") + (T.N++ < 40 ? F(1) : "");
  public new static int /*@x2*/K = 5;
  public new static string /*@x3*/F(int a) => T.L(a, "A.F(int)") + A.Prv();
  public new static string /*@x4*/F(string a) => T.L(a, "A.F(string)") + A.Prv() + (T.N++ < 40 ? global::N2.B.K : "");
}
namespace N2 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F("s")); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::A.G((short)4)); T.N = 0; Console.WriteLine(G(2L)); T.N = 0; Console.WriteLine(global::A.F(1)); }
  public new static int /*@x5*/K => 51;
  public new static string /*@x6*/G(short a) => T.L(a, "B.G(short)") + B.Prv();
  internal new static string /*@x7*/G(long a) => T.L(a, "B.G(long)") + (T.N++ < 40 ? global::A.K : "");
} }
namespace N2 { class C : global::A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(F(1)); }
  internal new static string /*@x8*/H(long a) => T.L(a, "C.H(long)") + (T.N++ < 40 ? global::N2.C.H(2L) : "");
} }
class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F("s")); T.N = 0; Console.WriteLine(global::N2.B.G((short)4)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::A.K); }
  public new const int /*@x9*/K = 8;
}
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
