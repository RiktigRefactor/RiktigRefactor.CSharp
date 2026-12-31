// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N2.B --widen-accessibility
// ATTACK x3 D
// ATTACK x4 A --widen-accessibility
// ATTACK x5 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::D.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::A.H(2L)); T.N = 0; Console.WriteLine(global::A.H(2L)); }
  internal new static string /*@x1*/H(long a) => T.L(a, "A.H(long)") + (T.N++ < 40 ? global::N2.C.K : "");
  internal new static int /*@x2*/K => 50;
}
namespace N2 { class B : global::A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::A.H(2L)); T.N = 0; Console.WriteLine(G("s")); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(G("s")); }
  internal new static string /*@x3*/G(string a) => T.L(a, "B.G(string)");
} }
namespace N2 { class C : global::N2.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::A.H(2L)); T.N = 0; Console.WriteLine(K); }
  public new static int /*@x4*/K = 7;
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.G("s")); T.N = 0; Console.WriteLine(global::D.H((short)4)); T.N = 0; Console.WriteLine(global::A.H(2L)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::A.H(2L)); }
  internal new static string /*@x5*/H(short a) => T.L(a, "D.H(short)");
}
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
