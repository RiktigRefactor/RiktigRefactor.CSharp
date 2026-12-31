// ATTACK x1 N1.C --widen-accessibility
// ATTACK x2 N1.C --widen-accessibility
// ATTACK x3 N1.A --widen-accessibility
// ATTACK x4 N1.B --widen-accessibility
// ATTACK x5 N1.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); }
  internal new static string /*@x1*/H(short a) => T.L(a, "A.H(short)") + (T.N++ < 40 ? H((short)4) : "");
} }
namespace N1 { class B : global::N1.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.G(2L)); T.N = 0; Console.WriteLine(global::N1.D.F(2L)); T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.D.F(2L)); T.N = 0; Console.WriteLine(H((short)4)); }
  internal new static string /*@x2*/F(long a) => T.L(a, "B.F(long)") + B.Prv();
} }
namespace N1 { class C : global::N1.A { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(H((short)4)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N1.B.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); }
  public new static string /*@x3*/G(long a) => T.L(a, "C.G(long)") + C.Prv() + (T.N++ < 40 ? global::N1.D.F(2L) : "");
  internal new static int /*@x4*/K => 52;
} }
namespace N1 { class D : global::N1.B { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(F(2L)); T.N = 0; Console.WriteLine(global::N1.D.F(2L)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.C.G(2L)); }
  public new static string /*@x5*/F(long a) => T.L(a, "D.F(long)") + D.Prv();
} }
class M { static void Main() { global::N1.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
