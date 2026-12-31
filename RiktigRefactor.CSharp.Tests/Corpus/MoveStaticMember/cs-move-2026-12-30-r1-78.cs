// ATTACK x1 B --widen-accessibility
// ATTACK x2 A --widen-accessibility
// ATTACK x3 B
// ATTACK x4 A
// ATTACK x5 N1.C --widen-accessibility
// ATTACK x6 A
// ATTACK x7 B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::B.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H("s")); }
  internal new const int /*@x1*/K = 5;
}
class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::N2.D.F(2L)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(global::A.K); }
  public new static string /*@x2*/G(short a) => T.L(a, "B.G(short)");
}
namespace N1 { class C : global::A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N2.D.F(2L)); }
  public new static string /*@x3*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::N2.D.F(2L) : "");
  public new static string /*@x4*/H(short a) => T.L(a, "C.H(short)");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::B.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.C.H((short)4)); }
  public new static string /*@x5*/G(long a) => T.L(a, "D.G(long)");
  internal new static string /*@x6*/H(object a) => T.L(a, "D.H(object)") + D.Prv();
  public new static string /*@x7*/F(long a) => T.L(a, "D.F(long)") + D.Prv();
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
