// ATTACK x1 N2.D --widen-accessibility
// ATTACK x2 N2.D
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(G(1)); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.B.H(2L)); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.A.G(1)); }
  internal new static string /*@x1*/G(int a) => T.L(a, "A.G(int)") + A.Prv();
} }
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.H(2L)); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(H(2L)); T.N = 0; Console.WriteLine(global::N2.B.H(2L)); T.N = 0; Console.WriteLine(global::N2.A.G(1)); }
  internal new static string /*@x2*/H(long a) => T.L(a, "B.H(long)") + (T.N++ < 40 ? global::N2.A.G(1) : "");
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.A.G(1)); T.N = 0; Console.WriteLine(global::N2.B.H(2L)); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.A.G(1)); }
  internal new static string /*@x3*/G(short a) => T.L(a, "C.G(short)");
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.H(2L)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(H((object)3)); T.N = 0; Console.WriteLine(global::N2.D.H((object)3)); T.N = 0; Console.WriteLine(global::N2.A.G(1)); }
  internal new static string /*@x4*/H(object a) => T.L(a, "D.H(object)") + D.Prv();
} }
class M { static void Main() { global::N2.A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
