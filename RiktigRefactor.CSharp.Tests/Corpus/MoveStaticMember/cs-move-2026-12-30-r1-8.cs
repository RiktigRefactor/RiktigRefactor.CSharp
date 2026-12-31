// ATTACK x1 N1.B
// ATTACK x2 A
// ATTACK x3 D
// ATTACK x4 D --widen-accessibility
// ATTACK x5 A
// ATTACK x6 N1.B
// ATTACK x7 D --widen-accessibility
// ATTACK x8 D
// ATTACK x9 N1.B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H(1)); }
  internal new const int /*@x1*/K = 5;
}
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::D.K); }
  internal new static int /*@x2*/K => 51;
  public new static string /*@x3*/G(string a) => T.L(a, "B.G(string)") + (T.N++ < 40 ? F("s") : "");
  internal new static string /*@x4*/F(string a) => T.L(a, "B.F(string)");
  public new static string /*@x5*/G(int a) => T.L(a, "B.G(int)") + (T.N++ < 40 ? global::N1.C.H(1) : "");
} }
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.K); }
  internal new static int /*@x6*/K = 7;
  public new static string /*@x7*/F(short a) => T.L(a, "C.F(short)");
  internal new static string /*@x8*/H(int a) => T.L(a, "C.H(int)") + C.Prv() + (T.N++ < 40 ? global::N1.B.G(1) : "");
} }
class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G(1)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.H(1)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N1.B.G("s")); }
  internal new static int /*@x9*/K = 8;
}
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
