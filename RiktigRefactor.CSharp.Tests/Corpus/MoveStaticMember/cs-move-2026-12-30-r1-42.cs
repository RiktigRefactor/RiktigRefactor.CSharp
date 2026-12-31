// ATTACK x1 B
// ATTACK x2 N2.A
// ATTACK x3 N2.A --widen-accessibility
// ATTACK x4 C --widen-accessibility
// ATTACK x5 N2.A --widen-accessibility
// ATTACK x6 C
// ATTACK x7 N2.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.H(1)); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::B.G(2L)); }
  internal new const int /*@x1*/K = 5;
} }
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H(1)); T.N = 0; Console.WriteLine(global::N2.D.G("s")); T.N = 0; Console.WriteLine(G(2L)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.D.K); }
  internal new static string /*@x2*/G(long a) => T.L(a, "B.G(long)");
}
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::B.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.G("s")); T.N = 0; Console.WriteLine(global::N2.D.G("s")); T.N = 0; Console.WriteLine(global::N2.D.H(1)); }
  public new static string /*@x3*/G(short a) => T.L(a, "C.G(short)");
}
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N2.D.H(1)); T.N = 0; Console.WriteLine(global::C.G((short)4)); T.N = 0; Console.WriteLine(global::B.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.G((short)4)); }
  public new static string /*@x4*/G(string a) => T.L(a, "D.G(string)") + D.Prv() + (T.N++ < 40 ? global::C.G((short)4) : "");
  internal new static string /*@x5*/H(int a) => T.L(a, "D.H(int)") + (T.N++ < 40 ? global::C.G((short)4) : "");
  public new static string /*@x6*/G(short a) => T.L(a, "D.G(short)") + D.Prv() + (T.N++ < 40 ? global::C.G((short)4) : "");
  public new static int /*@x7*/K = 8;
} }
class M { static void Main() { global::N2.A.Run(); global::B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
